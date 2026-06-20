using FluentValidation;

namespace AuthTemplate.Application.Features.Users.AssignRoleToUser;

public sealed class AssignRoleToUserCommandValidator : AbstractValidator<AssignRoleToUserCommand>
{
    public AssignRoleToUserCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.RoleName)
            .NotEmpty()
            .MaximumLength(64);
    }
}
