using AuthTemplate.Application.Common.Interfaces;

namespace AuthTemplate.Infrastructure.Services;

public sealed class PermissionService : IPermissionService
{
    private readonly IPermissionRepository _permissionRepository;

    public PermissionService(IPermissionRepository permissionRepository)
    {
        _permissionRepository = permissionRepository;
    }

    public Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default)
    {
        return _permissionRepository.UserHasPermissionAsync(userId, permission, cancellationToken);
    }
}
