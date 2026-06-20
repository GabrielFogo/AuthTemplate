using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Domain.Entities;

namespace AuthTemplate.Application.Features.Users.GrantPermissionToUser;

public sealed class GrantPermissionToUserCommandHandler : ICommandHandler<GrantPermissionToUserCommand, Unit>
{
    private readonly IUserRepository _userRepository;
    private readonly IPermissionRepository _permissionRepository;

    public GrantPermissionToUserCommandHandler(
        IUserRepository userRepository,
        IPermissionRepository permissionRepository)
    {
        _userRepository = userRepository;
        _permissionRepository = permissionRepository;
    }

    public async Task<Unit> Handle(GrantPermissionToUserCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(command.UserId, cancellationToken)
            ?? throw new NotFoundException("User", command.UserId);

        var permission = await _permissionRepository.GetByNameAsync(command.PermissionName, cancellationToken)
            ?? throw new NotFoundException($"Permission '{command.PermissionName}' was not found.");

        var alreadyGranted = await _permissionRepository.UserHasDirectPermissionAsync(
            user.Id,
            permission.Id,
            cancellationToken);

        if (alreadyGranted)
        {
            throw new ConflictException(
                $"User already has the direct permission '{command.PermissionName}'.");
        }

        await _permissionRepository.AddUserPermissionAsync(
            new UserPermission(user.Id, permission.Id),
            cancellationToken);

        return Unit.Value;
    }
}
