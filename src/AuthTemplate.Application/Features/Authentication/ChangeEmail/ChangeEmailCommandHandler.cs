using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Domain.ValueObjects;

namespace AuthTemplate.Application.Features.Authentication.ChangeEmail;

public sealed class ChangeEmailCommandHandler : ICommandHandler<ChangeEmailCommand, Unit>
{
    private readonly ICurrentUserService _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;

    public ChangeEmailCommandHandler(
        ICurrentUserService currentUser,
        IUserRepository userRepository,
        IIdentityService identityService)
    {
        _currentUser = currentUser;
        _userRepository = userRepository;
        _identityService = identityService;
    }

    public async Task<Unit> Handle(ChangeEmailCommand command, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId
            ?? throw new UnauthorizedException("The request is not authenticated.");

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User", userId);

        var passwordValid = await _identityService.CheckPasswordAsync(user, command.CurrentPassword, cancellationToken);

        if (!passwordValid)
        {
            throw new BadRequestException("The current password is incorrect.");
        }

        var newEmail = Email.Create(command.NewEmail).Value;

        if (await _userRepository.ExistsByEmailAsync(newEmail, cancellationToken))
        {
            throw new ConflictException($"The email '{newEmail}' is already in use.");
        }

        var result = await _identityService.ChangeEmailAsync(user, newEmail, cancellationToken);

        if (result.Failed)
        {
            throw new BadRequestException(string.Join(" ", result.Errors));
        }

        return Unit.Value;
    }
}
