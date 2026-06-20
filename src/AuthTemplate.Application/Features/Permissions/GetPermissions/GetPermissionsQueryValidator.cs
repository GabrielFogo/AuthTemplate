using FluentValidation;

namespace AuthTemplate.Application.Features.Permissions.GetPermissions;

public sealed class GetPermissionsQueryValidator : AbstractValidator<GetPermissionsQuery>
{
    public GetPermissionsQueryValidator()
    {
    }
}
