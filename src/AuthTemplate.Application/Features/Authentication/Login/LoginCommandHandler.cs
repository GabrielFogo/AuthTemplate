using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;

namespace AuthTemplate.Application.Features.Authentication.Login;

public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, AuthenticationResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;
    private readonly AuthenticationTokenIssuer _tokenIssuer;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IIdentityService identityService,
        AuthenticationTokenIssuer tokenIssuer)
    {
        _userRepository = userRepository;
        _identityService = identityService;
        _tokenIssuer = tokenIssuer;
    }

    public async Task<AuthenticationResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(command.Email, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedException("Invalid credentials.");
        }

        if (!user.IsActive)
        {
            throw new ForbiddenException("The user account is deactivated.");
        }

        var passwordValid = await _identityService.CheckPasswordAsync(user, command.Password, cancellationToken);

        if (!passwordValid)
        {
            throw new UnauthorizedException("Invalid credentials.");
        }

        return await _tokenIssuer.IssueAsync(user, cancellationToken);
    }
}
