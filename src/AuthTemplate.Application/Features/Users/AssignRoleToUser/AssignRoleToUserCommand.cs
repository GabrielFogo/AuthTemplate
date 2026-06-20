using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Users.AssignRoleToUser;

public sealed record AssignRoleToUserCommand(Guid UserId, string RoleName) : ICommand;
