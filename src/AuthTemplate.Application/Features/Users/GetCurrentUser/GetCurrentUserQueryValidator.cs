using FluentValidation;

namespace AuthTemplate.Application.Features.Users.GetCurrentUser;

public sealed class GetCurrentUserQueryValidator : AbstractValidator<GetCurrentUserQuery>
{
    public GetCurrentUserQueryValidator()
    {
    }
}
