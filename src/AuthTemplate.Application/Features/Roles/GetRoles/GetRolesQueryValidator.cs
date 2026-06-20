using FluentValidation;

namespace AuthTemplate.Application.Features.Roles.GetRoles;

public sealed class GetRolesQueryValidator : AbstractValidator<GetRolesQuery>
{
    public GetRolesQueryValidator()
    {
    }
}
