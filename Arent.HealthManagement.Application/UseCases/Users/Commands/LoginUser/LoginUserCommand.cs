using Arent.HealthManagement.Application.Common;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Users.Commands.LoginUser;

public class LoginUserCommand : IRequest<Result<LoginResponse>>
{
    public string UsernameOrEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}