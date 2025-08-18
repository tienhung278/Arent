using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.HealthArticles;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.HealthArticles.Queries.GetArticlesByCategory;

public class GetArticlesByCategoryQuery : IRequest<Result<PaginatedResult<ArticleSummaryDto>>>
{
    public GetArticlesByCategoryQuery(int categoryId, int? userId = null, int pageNumber = 1, int pageSize = 10)
    {
        CategoryId = categoryId;
        UserId = userId;
        PageNumber = pageNumber > 0 ? pageNumber : 1;
        PageSize = pageSize > 0 ? pageSize : 10;
    }

    public int CategoryId { get; set; }
    public int? UserId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}