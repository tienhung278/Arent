using System.Security.Claims;
using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.HealthArticles;
using Arent.HealthManagement.Application.UseCases.HealthArticles.Queries.GetArticlesByCategory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arent.HealthManagement.WebApi.Controllers;

[Authorize]
public class HealthArticlesController : ApiController
{
    [HttpGet("category/{categoryId:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<PaginatedResult<ArticleSummaryDto>>> GetByCategory(
        int categoryId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        // Get user ID from claims if user is authenticated
        int? userId = null;
        if (User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var parsedUserId)) userId = parsedUserId;
        }

        var query = new GetArticlesByCategoryQuery(categoryId, userId, pageNumber, pageSize);
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}