using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;

namespace AuthTemplate.Application.Features.Users.AssignRoleToUser;

public sealed class AssignRoleToUserCommandHandler : ICommandHandler<AssignRoleToUserCommand, Unit>
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IIdentityService _identityService;

    public AssignRoleToUserCommandHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IIdentityService identityService)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _identityService = identityService;
    }

    public async Task<Unit> Handle(AssignRoleToUserCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(command.UserId, cancellationToken)
            ?? throw new NotFoundException("User", command.UserId);

        var role = await _roleRepository.GetByNameAsync(command.RoleName, cancellationToken)
            ?? throw new NotFoundException($"Role '{command.RoleName}' was not found.");

        var result = await _identityService.AddToRoleAsync(user, role.Name!, cancellationToken);

        if (result.Failed)
        {
            throw new BadRequestException(string.Join(" ", result.Errors));
        }

        return Unit.Value;
    }
}
