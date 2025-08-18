using System.Linq.Expressions;
using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.HealthArticles;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using AutoMapper;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.HealthArticles.Queries.GetArticlesByCategory;

public class
    GetArticlesByCategoryQueryHandler : IRequestHandler<GetArticlesByCategoryQuery,
    Result<PaginatedResult<ArticleSummaryDto>>>
{
    private readonly IHealthArticleRepository _healthArticleRepository;
    private readonly IMapper _mapper;
    private readonly IUserArticleFavoriteRepository _userArticleFavoriteRepository;

    public GetArticlesByCategoryQueryHandler(
        IHealthArticleRepository healthArticleRepository,
        IUserArticleFavoriteRepository userArticleFavoriteRepository,
        IMapper mapper)
    {
        _healthArticleRepository = healthArticleRepository;
        _userArticleFavoriteRepository = userArticleFavoriteRepository;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResult<ArticleSummaryDto>>> Handle(GetArticlesByCategoryQuery request,
        CancellationToken cancellationToken)
    {
        // Define filter for published articles in the specified category
        Expression<Func<HealthArticle, bool>> filter = a =>
            a.CategoryId == request.CategoryId &&
            a.IsPublished;

        // Get paginated articles
        var paginatedArticles = await _healthArticleRepository.GetPaginatedAsync(
            request.PageNumber,
            request.PageSize,
            filter,
            a => a.PublishedAt ?? a.CreatedAt,
            true,
            a => a.Category);

        // Map to DTOs
        var articleDtos = _mapper.Map<List<ArticleSummaryDto>>(paginatedArticles.Items);

        // Check if articles are favorited by the user
        if (request.UserId.HasValue && articleDtos.Any())
        {
            var articleIds = paginatedArticles.Items.Select(a => a.Id).ToList();
            var favorites = await _userArticleFavoriteRepository.FindAsync(f =>
                f.UserId == request.UserId.Value &&
                articleIds.Contains(f.ArticleId));

            var favoritedArticleIds = favorites.Select(f => f.ArticleId).ToHashSet();

            foreach (var articleDto in articleDtos)
                articleDto.IsFavorited = favoritedArticleIds.Contains(articleDto.Id);
        }

        // Create paginated result
        var result = new PaginatedResult<ArticleSummaryDto>(
            articleDtos,
            paginatedArticles.TotalCount,
            request.PageNumber,
            request.PageSize);

        return Result<PaginatedResult<ArticleSummaryDto>>.Success(result);
    }
}