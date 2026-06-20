using FluentValidation;

namespace AuthTemplate.Application.Features.Users.GrantPermissionToUser;

public sealed class GrantPermissionToUserCommandValidator : AbstractValidator<GrantPermissionToUserCommand>
{
    public GrantPermissionToUserCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.PermissionName)
            .NotEmpty()
            .MaximumLength(128);
    }
}
