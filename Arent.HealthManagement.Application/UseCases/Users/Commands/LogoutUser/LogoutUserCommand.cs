using Arent.HealthManagement.Application.Common;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Users.Commands.LogoutUser;

public class LogoutUserCommand : IRequest<Result<bool>>
{
    public int UserId { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
}