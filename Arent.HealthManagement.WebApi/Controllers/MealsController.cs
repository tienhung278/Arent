using System.Security.Claims;
using Arent.HealthManagement.Application.DTOs.Meals;
using Arent.HealthManagement.Application.UseCases.Meals.Queries.GetRecentMeals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arent.HealthManagement.WebApi.Controllers;

[Authorize]
public class MealsController : ApiController
{
    [HttpGet("recent")]
    public async Task<ActionResult<IEnumerable<MealDto>>> GetRecentMeals([FromQuery] int count = 10)
    {
        // Get user ID from claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId)) return Unauthorized();

        var query = new GetRecentMealsQuery(userId, count);
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}