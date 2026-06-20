using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;

namespace AuthTemplate.Application.Features.Authentication.ChangePassword;

public sealed class ChangePasswordCommandHandler : ICommandHandler<ChangePasswordCommand, Unit>
{
    private readonly ICurrentUserService _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;

    public ChangePasswordCommandHandler(
        ICurrentUserService currentUser,
        IUserRepository userRepository,
        IIdentityService identityService)
    {
        _currentUser = currentUser;
        _userRepository = userRepository;
        _identityService = identityService;
    }

    public async Task<Unit> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId
            ?? throw new UnauthorizedException("The request is not authenticated.");

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User", userId);

        var result = await _identityService.ChangePasswordAsync(
            user,
            command.CurrentPassword,
            command.NewPassword,
            cancellationToken);

        if (result.Failed)
        {
            throw new BadRequestException(string.Join(" ", result.Errors));
        }

        return Unit.Value;
    }
}
