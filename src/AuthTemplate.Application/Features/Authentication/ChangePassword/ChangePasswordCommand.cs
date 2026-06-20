using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Authentication.ChangePassword;

public sealed record ChangePasswordCommand(string CurrentPassword, string NewPassword) : ICommand;
