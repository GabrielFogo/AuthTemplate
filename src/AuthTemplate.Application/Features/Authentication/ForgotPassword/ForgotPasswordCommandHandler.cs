using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Interfaces;

namespace AuthTemplate.Application.Features.Authentication.ForgotPassword;

public sealed class ForgotPasswordCommandHandler : ICommandHandler<ForgotPasswordCommand, ForgotPasswordResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;

    public ForgotPasswordCommandHandler(
        IUserRepository userRepository,
        IIdentityService identityService)
    {
        _userRepository = userRepository;
        _identityService = identityService;
    }

    public async Task<ForgotPasswordResponse> Handle(ForgotPasswordCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(command.Email, cancellationToken);

        if (user is null)
        {
            return new ForgotPasswordResponse(command.Email, null);
        }

        var resetToken = await _identityService.GeneratePasswordResetTokenAsync(user, cancellationToken);

        return new ForgotPasswordResponse(command.Email, resetToken);
    }
}
