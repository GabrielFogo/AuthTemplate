using System.Net;

namespace AuthTemplate.Integration;

public sealed class AuthorizationTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string AdminEmail = "admin@authtemplate.local";
    private const string AdminPassword = "Admin#12345";

    private readonly CustomWebApplicationFactory _factory;

    public AuthorizationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/users/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PermissionEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/permissions");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PermissionEndpoint_AsAdministrator_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var admin = await client.LoginAsync(AdminEmail, AdminPassword);
        client.Authorize(admin.AccessToken);

        var response = await client.GetAsync("/api/permissions");

        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task PermissionEndpoint_AsUserWithoutPermission_ReturnsForbidden()
    {
        var client = _factory.CreateClient();
        var user = await client.RegisterUserAsync();
        client.Authorize(user.AccessToken);

        var response = await client.GetAsync("/api/permissions");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CurrentUser_AsAuthenticatedUser_ReturnsProfile()
    {
        var client = _factory.CreateClient();
        var user = await client.RegisterUserAsync();
        client.Authorize(user.AccessToken);

        var response = await client.GetAsync("/api/users/me");

        response.EnsureSuccessStatusCode();
        var profile = await response.ReadDataAsync<UserProfile>();
        Assert.Equal(user.Email, profile.Email);
    }

    private sealed record UserProfile(Guid Id, string Email, string UserName);
}
