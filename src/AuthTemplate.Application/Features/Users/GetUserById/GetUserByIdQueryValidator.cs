using FluentValidation;

namespace AuthTemplate.Application.Features.Users.GetUserById;

public sealed class GetUserByIdQueryValidator : AbstractValidator<GetUserByIdQuery>
{
    public GetUserByIdQueryValidator()
    {
        RuleFor(query => query.UserId)
            .NotEmpty();
    }
}
