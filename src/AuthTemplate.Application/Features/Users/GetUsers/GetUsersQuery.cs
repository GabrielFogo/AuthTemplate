using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Responses;

namespace AuthTemplate.Application.Features.Users.GetUsers;

public sealed record GetUsersQuery(int Page = 1, int PageSize = 20, string? Search = null)
    : IQuery<PagedResult<UserDto>>;
