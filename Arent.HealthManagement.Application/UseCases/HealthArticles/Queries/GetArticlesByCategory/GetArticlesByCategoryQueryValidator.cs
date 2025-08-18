using FluentValidation;

namespace Arent.HealthManagement.Application.UseCases.HealthArticles.Queries.GetArticlesByCategory;

public class GetArticlesByCategoryQueryValidator : AbstractValidator<GetArticlesByCategoryQuery>
{
    public GetArticlesByCategoryQueryValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category ID must be greater than 0");

        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("User ID must be greater than 0")
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.PageNumber)
            .GreaterThan(0).WithMessage("Page number must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("Page size must be greater than 0")
            .LessThanOrEqualTo(100).WithMessage("Page size must not exceed 100");
    }
}