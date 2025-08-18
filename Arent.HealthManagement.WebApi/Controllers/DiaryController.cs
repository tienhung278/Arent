using System.Security.Claims;
using Arent.HealthManagement.Application.DTOs.Diary;
using Arent.HealthManagement.Application.UseCases.Diary.Queries.GetDiaryEntriesByDate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arent.HealthManagement.WebApi.Controllers;

[Authorize]
public class DiaryController : ApiController
{
    [HttpGet("date/{date}")]
    public async Task<ActionResult<IEnumerable<DiaryEntryDto>>> GetByDate(DateTime date)
    {
        // Get user ID from claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId)) return Unauthorized();

        var utcDate = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        var query = new GetDiaryEntriesByDateQuery(userId, utcDate);
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}