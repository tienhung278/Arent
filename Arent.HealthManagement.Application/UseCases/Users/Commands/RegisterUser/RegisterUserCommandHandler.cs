using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.Interfaces;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Application.Interfaces.Services;
using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.Domain.Enums;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Users.Commands.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<int>>
{
    private readonly IAuthService _authService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        IAuthService authService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _authService = authService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        // Check if username or email already exists
        if (await _userRepository.UsernameExistsAsync(request.Username))
            return Result<int>.Failure("Username already exists");

        if (await _userRepository.EmailExistsAsync(request.Email)) return Result<int>.Failure("Email already exists");

        // Hash the password
        var passwordHash = await _authService.HashPasswordAsync(request.Password);

        // Add validation for password hash
        if (string.IsNullOrWhiteSpace(passwordHash)) return Result<int>.Failure("Failed to hash password");

        // Parse gender from string to enum
        var gender = Gender.NotSpecified;
        if (!string.IsNullOrWhiteSpace(request.Gender))
            if (!Enum.TryParse(request.Gender, true, out gender))
                gender = Gender.NotSpecified;

        // Create user entity
        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            Profile = new UserProfile
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                Gender = gender,
                HeightCm = request.Height.HasValue ? (decimal?)request.Height.Value : null
            }
        };

        // Add user to repository
        await _userRepository.AddAsync(user);

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(user.Id);
    }
}