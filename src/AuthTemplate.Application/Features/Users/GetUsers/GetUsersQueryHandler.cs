using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Application.Common.Mappings;
using AuthTemplate.Application.Common.Responses;

namespace AuthTemplate.Application.Features.Users.GetUsers;

public sealed class GetUsersQueryHandler : IQueryHandler<GetUsersQuery, PagedResult<UserDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;

    public GetUsersQueryHandler(IUserRepository userRepository, IIdentityService identityService)
    {
        _userRepository = userRepository;
        _identityService = identityService;
    }

    public async Task<PagedResult<UserDto>> Handle(GetUsersQuery query, CancellationToken cancellationToken)
    {
        var (users, totalCount) = await _userRepository.GetPagedAsync(
            query.Page,
            query.PageSize,
            query.Search,
            cancellationToken);

        var items = new List<UserDto>(users.Count);

        foreach (var user in users)
        {
            var roles = await _identityService.GetRolesAsync(user, cancellationToken);
            items.Add(user.ToDto(roles));
        }

        return new PagedResult<UserDto>(items, query.Page, query.PageSize, totalCount);
    }
}
