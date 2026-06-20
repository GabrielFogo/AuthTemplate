using AuthTemplate.Application.Common.Models;
using AuthTemplate.Domain.Entities;

namespace AuthTemplate.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<Result> CreateUserAsync(User user, string password, CancellationToken cancellationToken = default);

    Task<bool> CheckPasswordAsync(User user, string password, CancellationToken cancellationToken = default);

    Task<Result> ChangePasswordAsync(User user, string currentPassword, string newPassword, CancellationToken cancellationToken = default);

    Task<string> GeneratePasswordResetTokenAsync(User user, CancellationToken cancellationToken = default);

    Task<Result> ResetPasswordAsync(User user, string token, string newPassword, CancellationToken cancellationToken = default);

    Task<string> GenerateEmailConfirmationTokenAsync(User user, CancellationToken cancellationToken = default);

    Task<Result> ConfirmEmailAsync(User user, string token, CancellationToken cancellationToken = default);

    Task<Result> ChangeEmailAsync(User user, string newEmail, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetRolesAsync(User user, CancellationToken cancellationToken = default);

    Task<Result> AddToRoleAsync(User user, string roleName, CancellationToken cancellationToken = default);
}
