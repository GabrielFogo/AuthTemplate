using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;

namespace AuthTemplate.Application.Features.Users.GetCurrentUser;

public sealed record GetCurrentUserQuery : IQuery<UserDto>;
