using System.Security.Claims;
using Arent.HealthManagement.Application.DTOs.Exercises;
using Arent.HealthManagement.Application.UseCases.Exercises.Queries.GetExercisesByDate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arent.HealthManagement.WebApi.Controllers;

[Authorize]
public class ExercisesController : ApiController
{
    [HttpGet("date/{date}")]
    public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetExercisesByDate(DateTime date)
    {
        // Get user ID from claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId)) return Unauthorized();

        var utcDate = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        var query = new GetExercisesByDateQuery(userId, utcDate);
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}