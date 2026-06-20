using AuthTemplate.Api.Extensions;
using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Responses;
using AuthTemplate.Application.Features.Users.AssignRoleToUser;
using AuthTemplate.Application.Features.Users.GetCurrentUser;
using AuthTemplate.Application.Features.Users.GetUserById;
using AuthTemplate.Application.Features.Users.GetUsers;
using AuthTemplate.Application.Features.Users.GrantPermissionToUser;
using AuthTemplate.Infrastructure.Identity;

namespace AuthTemplate.Api.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users");

        group.MapGet("/", async (int? page, int? pageSize, string? search, IQueryDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(new GetUsersQuery(page ?? 1, pageSize ?? 20, search), cancellationToken)))
            .RequirePermission(ApplicationPermissions.UsersRead)
            .WithSummary("List users.")
            .WithDescription("Returns a paged list of users. Requires the Users.Read permission.")
            .Produces<SuccessResponse<PagedResult<UserDto>>>(StatusCodes.Status200OK);

        group.MapGet("/me", async (IQueryDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(new GetCurrentUserQuery(), cancellationToken)))
            .RequireAuthorization()
            .WithSummary("Get the current user.")
            .WithDescription("Returns the profile of the authenticated user.")
            .Produces<SuccessResponse<UserDto>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapGet("/{id:guid}", async (Guid id, IQueryDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(new GetUserByIdQuery(id), cancellationToken)))
            .RequirePermission(ApplicationPermissions.UsersRead)
            .WithSummary("Get a user by id.")
            .WithDescription("Returns a single user. Requires the Users.Read permission.")
            .Produces<SuccessResponse<UserDto>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/roles", async (Guid id, AssignRoleRequest request, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                await dispatcher.Dispatch(new AssignRoleToUserCommand(id, request.RoleName), cancellationToken);
                return Results.Ok(new MessageResponse("The role has been assigned to the user."));
            })
            .RequirePermission(ApplicationPermissions.UsersUpdate)
            .WithSummary("Assign a role to a user.")
            .WithDescription("Assigns an existing role to a user. Requires the Users.Update permission.")
            .Produces<SuccessResponse<MessageResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/permissions", async (Guid id, GrantPermissionRequest request, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                await dispatcher.Dispatch(new GrantPermissionToUserCommand(id, request.PermissionName), cancellationToken);
                return Results.Ok(new MessageResponse("The permission has been granted to the user."));
            })
            .RequirePermission(ApplicationPermissions.UsersUpdate)
            .WithSummary("Grant a direct permission to a user.")
            .WithDescription("Grants a permission directly to a user. Requires the Users.Update permission.")
            .Produces<SuccessResponse<MessageResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }

    private sealed record AssignRoleRequest(string RoleName);

    private sealed record GrantPermissionRequest(string PermissionName);
}
