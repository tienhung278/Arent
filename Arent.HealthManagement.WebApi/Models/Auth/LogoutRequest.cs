using System.ComponentModel.DataAnnotations;

namespace Arent.HealthManagement.WebApi.Models.Auth;

public class LogoutRequest
{
    [Required] public string RefreshToken { get; set; } = string.Empty;
}