using AuthTemplate.Api.Extensions;
using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Responses;
using AuthTemplate.Application.Features.Roles.AssignPermissionToRole;
using AuthTemplate.Application.Features.Roles.CreateRole;
using AuthTemplate.Application.Features.Roles.GetRoles;
using AuthTemplate.Infrastructure.Identity;

namespace AuthTemplate.Api.Endpoints;

public static class RoleEndpoints
{
    public static IEndpointRouteBuilder MapRoleEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/roles").WithTags("Roles");

        group.MapGet("/", async (IQueryDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(new GetRolesQuery(), cancellationToken)))
            .RequirePermission(ApplicationPermissions.RolesRead)
            .WithSummary("List roles.")
            .WithDescription("Returns all roles with their permissions. Requires the Roles.Read permission.")
            .Produces<SuccessResponse<IReadOnlyList<RoleDto>>>(StatusCodes.Status200OK);

        group.MapPost("/", async (CreateRoleCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(command, cancellationToken)))
            .RequirePermission(ApplicationPermissions.RolesCreate)
            .WithSummary("Create a role.")
            .WithDescription("Creates a new role. Requires the Roles.Create permission.")
            .Produces<SuccessResponse<RoleDto>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/{id:guid}/permissions", async (Guid id, AssignPermissionRequest request, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                await dispatcher.Dispatch(new AssignPermissionToRoleCommand(id, request.PermissionName), cancellationToken);
                return Results.Ok(new MessageResponse("The permission has been assigned to the role."));
            })
            .RequirePermission(ApplicationPermissions.RolesManagePermissions)
            .WithSummary("Assign a permission to a role.")
            .WithDescription("Assigns an existing permission to a role. Requires the Roles.ManagePermissions permission.")
            .Produces<SuccessResponse<MessageResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }

    private sealed record AssignPermissionRequest(string PermissionName);
}
