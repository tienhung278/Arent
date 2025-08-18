using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.Interfaces;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Application.Interfaces.Services;
using Arent.HealthManagement.Domain.Entities;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Users.Commands.LoginUser;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, Result<LoginResponse>>
{
    private readonly IAuthService _authService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;

    public LoginUserCommandHandler(
        IUserRepository userRepository,
        IAuthService authService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _authService = authService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<LoginResponse>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        // Find user by username or email
        User? user = null;

        if (request.UsernameOrEmail.Contains('@'))
            user = await _userRepository.GetByEmailAsync(request.UsernameOrEmail);
        else
            user = await _userRepository.GetByUsernameAsync(request.UsernameOrEmail);

        if (user == null) return Result<LoginResponse>.Failure("Invalid username/email or password");

        // Verify password
        var isPasswordValid = await _authService.VerifyPasswordAsync(request.Password, user.PasswordHash);
        if (!isPasswordValid) return Result<LoginResponse>.Failure("Invalid username/email or password");

        // Generate JWT token
        var token = await _authService.GenerateJwtTokenAsync(user.Id);

        // Generate refresh token
        var refreshToken = await _authService.GenerateRefreshTokenAsync();

        // Create user session
        var session = new UserSession
        {
            UserId = user.Id,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            DeviceInfo = "Web"
        };

        // Add session to user
        user.Sessions.Add(session);

        // Update user
        _userRepository.Update(user);

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Create response
        var response = new LoginResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Token = token,
            RefreshToken = refreshToken
        };

        return Result<LoginResponse>.Success(response);
    }
}