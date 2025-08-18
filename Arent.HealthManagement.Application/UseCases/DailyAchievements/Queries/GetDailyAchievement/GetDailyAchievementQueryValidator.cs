using FluentValidation;

namespace Arent.HealthManagement.Application.UseCases.DailyAchievements.Queries.GetDailyAchievement;

public class GetDailyAchievementQueryValidator : AbstractValidator<GetDailyAchievementQuery>
{
    public GetDailyAchievementQueryValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("User ID must be greater than 0");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("Date cannot be in the future");
    }
}