using AuthTemplate.Application.Common.Models;

namespace AuthTemplate.Application.Common.Interfaces;

public interface IJwtTokenService
{
    AccessTokenResult GenerateAccessToken(
        Guid userId,
        string email,
        string userName,
        IEnumerable<string> roles,
        IEnumerable<string> permissions);

    RefreshTokenResult GenerateRefreshToken();
}
