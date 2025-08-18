using FluentValidation;

namespace Arent.HealthManagement.Application.UseCases.Exercises.Queries.GetExercisesByDate;

public class GetExercisesByDateQueryValidator : AbstractValidator<GetExercisesByDateQuery>
{
    public GetExercisesByDateQueryValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("User ID must be greater than 0");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("Date cannot be in the future");
    }
}