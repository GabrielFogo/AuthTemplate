using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Application.Common.Mappings;
using AuthTemplate.Domain.Entities;
using AuthTemplate.Domain.ValueObjects;

namespace AuthTemplate.Application.Features.Permissions.CreatePermission;

public sealed class CreatePermissionCommandHandler : ICommandHandler<CreatePermissionCommand, PermissionDto>
{
    private readonly IPermissionRepository _permissionRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CreatePermissionCommandHandler(
        IPermissionRepository permissionRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _permissionRepository = permissionRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<PermissionDto> Handle(CreatePermissionCommand command, CancellationToken cancellationToken)
    {
        var name = PermissionName.Create(command.Name).Value;

        if (await _permissionRepository.ExistsByNameAsync(name, cancellationToken))
        {
            throw new ConflictException($"A permission named '{name}' already exists.");
        }

        var permission = new Permission(name, command.Description, command.Group)
        {
            CreatedAtUtc = _dateTimeProvider.UtcNow
        };

        await _permissionRepository.AddAsync(permission, cancellationToken);

        return permission.ToDto();
    }
}
