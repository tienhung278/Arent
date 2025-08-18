using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.Meals;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Meals.Queries.GetRecentMeals;

public class GetRecentMealsQuery : IRequest<Result<IEnumerable<MealDto>>>
{
    public GetRecentMealsQuery(int userId, int count = 10)
    {
        UserId = userId;
        Count = count > 0 ? count : 10;
    }

    public int UserId { get; set; }
    public int Count { get; set; }
}