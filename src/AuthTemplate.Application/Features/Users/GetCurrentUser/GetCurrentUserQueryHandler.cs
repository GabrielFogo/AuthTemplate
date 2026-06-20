using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Application.Common.Mappings;

namespace AuthTemplate.Application.Features.Users.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler : IQueryHandler<GetCurrentUserQuery, UserDto>
{
    private readonly ICurrentUserService _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;

    public GetCurrentUserQueryHandler(
        ICurrentUserService currentUser,
        IUserRepository userRepository,
        IIdentityService identityService)
    {
        _currentUser = currentUser;
        _userRepository = userRepository;
        _identityService = identityService;
    }

    public async Task<UserDto> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId
            ?? throw new UnauthorizedException("The request is not authenticated.");

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User", userId);

        var roles = await _identityService.GetRolesAsync(user, cancellationToken);

        return user.ToDto(roles);
    }
}
