using AuthTemplate.Api.Extensions;
using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Application.Common.Responses;
using AuthTemplate.Application.Features.Permissions.CreatePermission;
using AuthTemplate.Application.Features.Permissions.GetPermissions;
using AuthTemplate.Infrastructure.Identity;

namespace AuthTemplate.Api.Endpoints;

public static class PermissionEndpoints
{
    public static IEndpointRouteBuilder MapPermissionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/permissions").WithTags("Permissions");

        group.MapGet("/", async (IQueryDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(new GetPermissionsQuery(), cancellationToken)))
            .RequirePermission(ApplicationPermissions.PermissionsRead)
            .WithSummary("List permissions.")
            .WithDescription("Returns all permissions stored in the database. Requires the Permissions.Read permission.")
            .Produces<SuccessResponse<IReadOnlyList<PermissionDto>>>(StatusCodes.Status200OK);

        group.MapPost("/", async (CreatePermissionCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(command, cancellationToken)))
            .RequirePermission(ApplicationPermissions.PermissionsCreate)
            .WithSummary("Create a permission.")
            .WithDescription("Creates a new permission that can be assigned to roles or users. Requires the Permissions.Create permission.")
            .Produces<SuccessResponse<PermissionDto>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }
}
