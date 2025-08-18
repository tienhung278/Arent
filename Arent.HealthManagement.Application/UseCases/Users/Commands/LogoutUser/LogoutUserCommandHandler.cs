using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.Interfaces;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Users.Commands.LogoutUser;

public class LogoutUserCommandHandler : IRequestHandler<LogoutUserCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;

    public LogoutUserCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        // Get user with sessions
        var user = await _userRepository.GetWithAllDataAsync(request.UserId);

        if (user == null) return Result<bool>.Failure("User not found");

        // Find the session with the matching refresh token
        var session = user.Sessions.FirstOrDefault(s => s.RefreshToken == request.RefreshToken);

        if (session == null) return Result<bool>.Failure("Session not found");

        // Remove the session
        user.Sessions.Remove(session);

        // Update user
        _userRepository.Update(user);

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}