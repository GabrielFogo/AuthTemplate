using FluentValidation;

namespace AuthTemplate.Application.Features.Permissions.CreatePermission;

public sealed class CreatePermissionCommandValidator : AbstractValidator<CreatePermissionCommand>
{
    public CreatePermissionCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(128)
            .Matches(@"^[A-Za-z][A-Za-z0-9]*\.[A-Za-z][A-Za-z0-9]*$")
            .WithMessage("Permission name must follow the 'Resource.Action' format, for example 'Users.Create'.");

        RuleFor(command => command.Description)
            .MaximumLength(256);

        RuleFor(command => command.Group)
            .MaximumLength(64);
    }
}
