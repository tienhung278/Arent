using System.ComponentModel.DataAnnotations;

namespace Arent.HealthManagement.WebApi.Models.Auth;

public class LoginRequest
{
    [Required] public string UsernameOrEmail { get; set; } = string.Empty;

    [Required] public string Password { get; set; } = string.Empty;
}