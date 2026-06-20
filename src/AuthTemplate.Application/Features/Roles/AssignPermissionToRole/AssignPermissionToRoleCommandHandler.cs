using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Domain.Entities;

namespace AuthTemplate.Application.Features.Roles.AssignPermissionToRole;

public sealed class AssignPermissionToRoleCommandHandler : ICommandHandler<AssignPermissionToRoleCommand, Unit>
{
    private readonly IRoleRepository _roleRepository;
    private readonly IPermissionRepository _permissionRepository;

    public AssignPermissionToRoleCommandHandler(
        IRoleRepository roleRepository,
        IPermissionRepository permissionRepository)
    {
        _roleRepository = roleRepository;
        _permissionRepository = permissionRepository;
    }

    public async Task<Unit> Handle(AssignPermissionToRoleCommand command, CancellationToken cancellationToken)
    {
        var role = await _roleRepository.GetByIdAsync(command.RoleId, cancellationToken)
            ?? throw new NotFoundException("Role", command.RoleId);

        var permission = await _permissionRepository.GetByNameAsync(command.PermissionName, cancellationToken)
            ?? throw new NotFoundException($"Permission '{command.PermissionName}' was not found.");

        if (await _roleRepository.HasPermissionAsync(role.Id, permission.Id, cancellationToken))
        {
            throw new ConflictException(
                $"Role already has the permission '{command.PermissionName}'.");
        }

        await _roleRepository.AddPermissionAsync(
            new RolePermission(role.Id, permission.Id),
            cancellationToken);

        return Unit.Value;
    }
}
