using Arent.HealthManagement.Application.Common;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Users.Commands.RegisterUser;

public class RegisterUserCommand : IRequest<Result<int>>
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public double? Height { get; set; }
}