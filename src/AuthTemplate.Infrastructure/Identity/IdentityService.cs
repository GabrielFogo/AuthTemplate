using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Application.Common.Models;
using AuthTemplate.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AuthTemplate.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<User> _userManager;

    public IdentityService(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result> CreateUserAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.CreateAsync(user, password);
        return ToResult(result);
    }

    public Task<bool> CheckPasswordAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        return _userManager.CheckPasswordAsync(user, password);
    }

    public async Task<Result> ChangePasswordAsync(User user, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        return ToResult(result);
    }

    public Task<string> GeneratePasswordResetTokenAsync(User user, CancellationToken cancellationToken = default)
    {
        return _userManager.GeneratePasswordResetTokenAsync(user);
    }

    public async Task<Result> ResetPasswordAsync(User user, string token, string newPassword, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
        return ToResult(result);
    }

    public Task<string> GenerateEmailConfirmationTokenAsync(User user, CancellationToken cancellationToken = default)
    {
        return _userManager.GenerateEmailConfirmationTokenAsync(user);
    }

    public async Task<Result> ConfirmEmailAsync(User user, string token, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.ConfirmEmailAsync(user, token);
        return ToResult(result);
    }

    public async Task<Result> ChangeEmailAsync(User user, string newEmail, CancellationToken cancellationToken = default)
    {
        var token = await _userManager.GenerateChangeEmailTokenAsync(user, newEmail);
        var result = await _userManager.ChangeEmailAsync(user, newEmail, token);
        return ToResult(result);
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(User user, CancellationToken cancellationToken = default)
    {
        var roles = await _userManager.GetRolesAsync(user);
        return roles.ToList();
    }

    public async Task<Result> AddToRoleAsync(User user, string roleName, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.AddToRoleAsync(user, roleName);
        return ToResult(result);
    }

    private static Result ToResult(IdentityResult identityResult)
    {
        return identityResult.Succeeded
            ? Result.Success()
            : Result.Failure(identityResult.Errors.Select(error => error.Description));
    }
}
