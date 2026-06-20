using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Infrastructure.Identity;
using Microsoft.AspNetCore.Http;

namespace AuthTemplate.CrossCutting.Services;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public Guid? UserId
    {
        get
        {
            var value = Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            return Guid.TryParse(value, out var userId) ? userId : null;
        }
    }

    public string? UserName =>
        Principal?.FindFirst(ClaimTypes.Name)?.Value
        ?? Principal?.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value;

    public string? Email =>
        Principal?.FindFirst(ClaimTypes.Email)?.Value
        ?? Principal?.FindFirst(JwtRegisteredClaimNames.Email)?.Value;

    public IReadOnlyList<string> Roles =>
        Principal?.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToList()
        ?? new List<string>();

    public IReadOnlyList<string> Permissions =>
        Principal?.FindAll(JwtTokenService.PermissionClaimType).Select(claim => claim.Value).ToList()
        ?? new List<string>();

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;
}
