using FluentValidation;

namespace Arent.HealthManagement.Application.UseCases.Meals.Queries.GetRecentMeals;

public class GetRecentMealsQueryValidator : AbstractValidator<GetRecentMealsQuery>
{
    public GetRecentMealsQueryValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("User ID must be greater than 0");

        RuleFor(x => x.Count)
            .GreaterThan(0).WithMessage("Count must be greater than 0")
            .LessThanOrEqualTo(100).WithMessage("Count must not exceed 100");
    }
}