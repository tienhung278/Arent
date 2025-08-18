namespace Arent.HealthManagement.Application.Interfaces.Services;

public interface IAuthService
{
    Task<string> GenerateJwtTokenAsync(int userId);
    Task<string> HashPasswordAsync(string password);
    Task<bool> VerifyPasswordAsync(string password, string hash);
    Task<string> GenerateRefreshTokenAsync();
    Task<bool> ValidateTokenAsync(string token);
    Task<int?> GetUserIdFromTokenAsync(string token);
}