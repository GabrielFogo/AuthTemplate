using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Application.Common.Responses;
using AuthTemplate.CrossCutting.Configurations;

namespace AuthTemplate.Api.Filters;

public sealed class PermissionEndpointFilter : IEndpointFilter
{
    private readonly string _permission;

    public PermissionEndpointFilter(string permission)
    {
        _permission = permission;
    }

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var httpContext = context.HttpContext;
        var correlationId = httpContext.Items[RequestConstants.CorrelationItemKey] as string;

        var currentUser = httpContext.RequestServices.GetRequiredService<ICurrentUserService>();

        if (!currentUser.IsAuthenticated || currentUser.UserId is null)
        {
            return Results.Json(
                new ErrorResponse(
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized.",
                    "Authentication is required to access this resource.",
                    correlationId),
                statusCode: StatusCodes.Status401Unauthorized);
        }

        var permissionService = httpContext.RequestServices.GetRequiredService<IPermissionService>();

        var hasPermission = await permissionService.HasPermissionAsync(
            currentUser.UserId.Value,
            _permission,
            httpContext.RequestAborted);

        if (!hasPermission)
        {
            return Results.Json(
                new ErrorResponse(
                    StatusCodes.Status403Forbidden,
                    "Forbidden.",
                    $"The permission '{_permission}' is required to access this resource.",
                    correlationId),
                statusCode: StatusCodes.Status403Forbidden);
        }

        return await next(context);
    }
}
