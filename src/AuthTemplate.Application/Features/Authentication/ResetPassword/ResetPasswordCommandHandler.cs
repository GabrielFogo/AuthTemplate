using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;

namespace AuthTemplate.Application.Features.Authentication.ResetPassword;

public sealed class ResetPasswordCommandHandler : ICommandHandler<ResetPasswordCommand, Unit>
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;

    public ResetPasswordCommandHandler(
        IUserRepository userRepository,
        IIdentityService identityService)
    {
        _userRepository = userRepository;
        _identityService = identityService;
    }

    public async Task<Unit> Handle(ResetPasswordCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(command.Email, cancellationToken);

        if (user is null)
        {
            throw new BadRequestException("The password reset request is invalid.");
        }

        var result = await _identityService.ResetPasswordAsync(
            user,
            command.Token,
            command.NewPassword,
            cancellationToken);

        if (result.Failed)
        {
            throw new BadRequestException(string.Join(" ", result.Errors));
        }

        return Unit.Value;
    }
}
