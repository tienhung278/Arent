using System.Security.Claims;
using Arent.HealthManagement.Application.UseCases.Users.Commands.LoginUser;
using Arent.HealthManagement.Application.UseCases.Users.Commands.LogoutUser;
using Arent.HealthManagement.Application.UseCases.Users.Commands.RegisterUser;
using Arent.HealthManagement.WebApi.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arent.HealthManagement.WebApi.Controllers;

public class AuthController : ApiController
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<int>> Register(RegisterRequest request)
    {
        var command = new RegisterUserCommand
        {
            Username = request.Username,
            Email = request.Email,
            Password = request.Password,
            FirstName = request.FirstName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Height = request.Height
        };

        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var command = new LoginUserCommand
        {
            UsernameOrEmail = request.UsernameOrEmail,
            Password = request.Password
        };

        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult<bool>> Logout(LogoutRequest request)
    {
        // Get user ID from claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId)) return Unauthorized();

        var command = new LogoutUserCommand
        {
            UserId = userId,
            RefreshToken = request.RefreshToken
        };

        var result = await Mediator.Send(command);
        return HandleResult(result);
    }
}