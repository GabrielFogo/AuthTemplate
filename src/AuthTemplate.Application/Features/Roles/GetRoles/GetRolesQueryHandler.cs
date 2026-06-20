using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Application.Common.Mappings;

namespace AuthTemplate.Application.Features.Roles.GetRoles;

public sealed class GetRolesQueryHandler : IQueryHandler<GetRolesQuery, IReadOnlyList<RoleDto>>
{
    private readonly IRoleRepository _roleRepository;

    public GetRolesQueryHandler(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<IReadOnlyList<RoleDto>> Handle(GetRolesQuery query, CancellationToken cancellationToken)
    {
        var roles = await _roleRepository.GetAllAsync(cancellationToken);

        return roles.Select(role => role.ToDto()).ToList();
    }
}
