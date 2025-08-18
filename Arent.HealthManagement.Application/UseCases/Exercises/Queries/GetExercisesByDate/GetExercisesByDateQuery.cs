using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.Exercises;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Exercises.Queries.GetExercisesByDate;

public class GetExercisesByDateQuery : IRequest<Result<IEnumerable<ExerciseDto>>>
{
    public GetExercisesByDateQuery(int userId, DateTime date)
    {
        UserId = userId;
        Date = date;
    }

    public int UserId { get; set; }
    public DateTime Date { get; set; }
}