using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Application.Common.Mappings;

namespace AuthTemplate.Application.Features.Permissions.GetPermissions;

public sealed class GetPermissionsQueryHandler : IQueryHandler<GetPermissionsQuery, IReadOnlyList<PermissionDto>>
{
    private readonly IPermissionRepository _permissionRepository;

    public GetPermissionsQueryHandler(IPermissionRepository permissionRepository)
    {
        _permissionRepository = permissionRepository;
    }

    public async Task<IReadOnlyList<PermissionDto>> Handle(GetPermissionsQuery query, CancellationToken cancellationToken)
    {
        var permissions = await _permissionRepository.GetAllAsync(cancellationToken);

        return permissions.Select(permission => permission.ToDto()).ToList();
    }
}
