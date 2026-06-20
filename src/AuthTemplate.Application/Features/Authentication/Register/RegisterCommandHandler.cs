using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Domain.Entities;
using AuthTemplate.Domain.ValueObjects;

namespace AuthTemplate.Application.Features.Authentication.Register;

public sealed class RegisterCommandHandler : ICommandHandler<RegisterCommand, AuthenticationResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;
    private readonly AuthenticationTokenIssuer _tokenIssuer;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IIdentityService identityService,
        AuthenticationTokenIssuer tokenIssuer,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _identityService = identityService;
        _tokenIssuer = tokenIssuer;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<AuthenticationResponse> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var email = Email.Create(command.Email).Value;

        if (await _userRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            throw new ConflictException($"A user with email '{email}' already exists.");
        }

        var user = new User
        {
            Email = email,
            UserName = command.UserName,
            FirstName = command.FirstName,
            LastName = command.LastName,
            CreatedAtUtc = _dateTimeProvider.UtcNow,
            EmailConfirmed = false
        };

        user.RaiseRegisteredEvent();

        var result = await _identityService.CreateUserAsync(user, command.Password, cancellationToken);

        if (result.Failed)
        {
            throw new ConflictException(string.Join(" ", result.Errors));
        }

        return await _tokenIssuer.IssueAsync(user, cancellationToken);
    }
}
