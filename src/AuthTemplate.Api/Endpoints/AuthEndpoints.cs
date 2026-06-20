using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Responses;
using AuthTemplate.Application.Features.Authentication;
using AuthTemplate.Application.Features.Authentication.ChangeEmail;
using AuthTemplate.Application.Features.Authentication.ChangePassword;
using AuthTemplate.Application.Features.Authentication.ConfirmEmail;
using AuthTemplate.Application.Features.Authentication.ForgotPassword;
using AuthTemplate.Application.Features.Authentication.Login;
using AuthTemplate.Application.Features.Authentication.Logout;
using AuthTemplate.Application.Features.Authentication.RefreshToken;
using AuthTemplate.Application.Features.Authentication.Register;
using AuthTemplate.Application.Features.Authentication.ResetPassword;
using AuthTemplate.Application.Features.Authentication.RevokeToken;

namespace AuthTemplate.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Authentication");

        group.MapPost("/register", async (RegisterCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(command, cancellationToken)))
            .AllowAnonymous()
            .WithSummary("Register a new user.")
            .WithDescription("Creates a new user account and returns access and refresh tokens.")
            .Produces<SuccessResponse<AuthenticationResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/login", async (LoginCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(command, cancellationToken)))
            .AllowAnonymous()
            .WithSummary("Authenticate a user.")
            .WithDescription("Validates credentials and returns access and refresh tokens.")
            .Produces<SuccessResponse<AuthenticationResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPost("/refresh-token", async (RefreshTokenCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(command, cancellationToken)))
            .AllowAnonymous()
            .WithSummary("Refresh authentication tokens.")
            .WithDescription("Exchanges a valid refresh token for a new access and refresh token pair.")
            .Produces<SuccessResponse<AuthenticationResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPost("/logout", async (LogoutCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                await dispatcher.Dispatch(command, cancellationToken);
                return Results.Ok(new MessageResponse("The session has been logged out."));
            })
            .AllowAnonymous()
            .WithSummary("Log out a session.")
            .WithDescription("Revokes the supplied refresh token.")
            .Produces<SuccessResponse<MessageResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPost("/revoke-token", async (RevokeTokenCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                await dispatcher.Dispatch(command, cancellationToken);
                return Results.Ok(new MessageResponse("The refresh token has been revoked."));
            })
            .RequireAuthorization()
            .WithSummary("Revoke a refresh token.")
            .WithDescription("Revokes a specific refresh token for the authenticated user.")
            .Produces<SuccessResponse<MessageResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/change-password", async (ChangePasswordCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                await dispatcher.Dispatch(command, cancellationToken);
                return Results.Ok(new MessageResponse("The password has been changed."));
            })
            .RequireAuthorization()
            .WithSummary("Change the current password.")
            .WithDescription("Changes the password for the authenticated user.")
            .Produces<SuccessResponse<MessageResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPost("/forgot-password", async (ForgotPasswordCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
                Results.Ok(await dispatcher.Dispatch(command, cancellationToken)))
            .AllowAnonymous()
            .WithSummary("Request a password reset.")
            .WithDescription("Generates a password reset token for the supplied email address.")
            .Produces<SuccessResponse<ForgotPasswordResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPost("/reset-password", async (ResetPasswordCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                await dispatcher.Dispatch(command, cancellationToken);
                return Results.Ok(new MessageResponse("The password has been reset."));
            })
            .AllowAnonymous()
            .WithSummary("Reset a password.")
            .WithDescription("Resets a password using a previously generated reset token.")
            .Produces<SuccessResponse<MessageResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPost("/change-email", async (ChangeEmailCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                await dispatcher.Dispatch(command, cancellationToken);
                return Results.Ok(new MessageResponse("The email address has been changed."));
            })
            .RequireAuthorization()
            .WithSummary("Change the current email address.")
            .WithDescription("Changes the email address for the authenticated user.")
            .Produces<SuccessResponse<MessageResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/confirm-email", async (ConfirmEmailCommand command, ICommandDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                await dispatcher.Dispatch(command, cancellationToken);
                return Results.Ok(new MessageResponse("The email address has been confirmed."));
            })
            .AllowAnonymous()
            .WithSummary("Confirm an email address.")
            .WithDescription("Confirms a user's email address using a confirmation token.")
            .Produces<SuccessResponse<MessageResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
