using FluentValidation;

namespace AuthTemplate.Application.Features.Roles.CreateRole;

public sealed class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(64)
            .Matches("^[A-Za-z][A-Za-z0-9_]*$")
            .WithMessage("Role name must start with a letter and contain only letters, digits, or underscores.");

        RuleFor(command => command.Description)
            .MaximumLength(256);
    }
}
