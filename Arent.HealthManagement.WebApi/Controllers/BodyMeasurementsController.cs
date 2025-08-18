using System.Security.Claims;
using Arent.HealthManagement.Application.DTOs.BodyMeasurements;
using Arent.HealthManagement.Application.UseCases.BodyMeasurements.Queries.GetBodyMeasurementByTimePeriod;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arent.HealthManagement.WebApi.Controllers;

[Authorize]
public class BodyMeasurementsController : ApiController
{
    [HttpGet("period/{period}")]
    public async Task<ActionResult<IEnumerable<BodyMeasurementDto>>> GetByTimePeriod(string period,
        [FromQuery] DateTime? referenceDate = null)
    {
        // Get user ID from claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId)) return Unauthorized();

        if (!Enum.TryParse<TimePeriod>(period, true, out var timePeriod))
            return BadRequest("Invalid time period. Valid values are: Day, Week, Month, Year, All");

        var query = new GetBodyMeasurementsByTimePeriodQuery(userId, timePeriod, referenceDate);
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}