using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;

namespace AuthTemplate.Application.Features.Users.GetUserById;

public sealed record GetUserByIdQuery(Guid UserId) : IQuery<UserDto>;
