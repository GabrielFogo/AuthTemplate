using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Application.Common.Mappings;

namespace AuthTemplate.Application.Features.Users.GetUserById;

public sealed class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;

    public GetUserByIdQueryHandler(IUserRepository userRepository, IIdentityService identityService)
    {
        _userRepository = userRepository;
        _identityService = identityService;
    }

    public async Task<UserDto> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(query.UserId, cancellationToken)
            ?? throw new NotFoundException("User", query.UserId);

        var roles = await _identityService.GetRolesAsync(user, cancellationToken);

        return user.ToDto(roles);
    }
}
