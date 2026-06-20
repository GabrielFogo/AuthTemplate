using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Application.Common.Mappings;
using AuthTemplate.Domain.Entities;

namespace AuthTemplate.Application.Features.Roles.CreateRole;

public sealed class CreateRoleCommandHandler : ICommandHandler<CreateRoleCommand, RoleDto>
{
    private readonly IRoleRepository _roleRepository;

    public CreateRoleCommandHandler(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<RoleDto> Handle(CreateRoleCommand command, CancellationToken cancellationToken)
    {
        if (await _roleRepository.ExistsByNameAsync(command.Name, cancellationToken))
        {
            throw new ConflictException($"A role named '{command.Name}' already exists.");
        }

        var role = new Role(command.Name, command.Description);

        await _roleRepository.AddAsync(role, cancellationToken);

        return role.ToDto();
    }
}
