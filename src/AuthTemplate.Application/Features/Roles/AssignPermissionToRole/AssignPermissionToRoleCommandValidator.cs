using FluentValidation;

namespace AuthTemplate.Application.Features.Roles.AssignPermissionToRole;

public sealed class AssignPermissionToRoleCommandValidator : AbstractValidator<AssignPermissionToRoleCommand>
{
    public AssignPermissionToRoleCommandValidator()
    {
        RuleFor(command => command.RoleId)
            .NotEmpty();

        RuleFor(command => command.PermissionName)
            .NotEmpty()
            .MaximumLength(128);
    }
}
