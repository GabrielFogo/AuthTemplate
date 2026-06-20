using System.Net;
using System.Net.Http.Json;

namespace AuthTemplate.Integration;

public sealed class AuthenticationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthenticationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsTokens()
    {
        var client = _factory.CreateClient();

        var result = await client.RegisterUserAsync();

        Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
        Assert.Equal("Bearer", result.TokenType);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokens()
    {
        var client = _factory.CreateClient();
        var email = $"login-{Guid.NewGuid():N}@authtemplate.local";
        await client.RegisterUserAsync(email);

        var result = await client.LoginAsync(email, "Str0ng#Password1");

        Assert.Equal(email, result.Email);
        Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var email = $"invalid-{Guid.NewGuid():N}@authtemplate.local";
        await client.RegisterUserAsync(email);

        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest(email, "Wrong#Password1"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithInvalidEmail_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest("not-an-email", "validuser", "Str0ng#Password1", "Test", "User"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RefreshToken_WithValidToken_ReturnsNewTokens()
    {
        var client = _factory.CreateClient();
        var registration = await client.RegisterUserAsync();

        var response = await client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshRequest(registration.RefreshToken));

        response.EnsureSuccessStatusCode();
        var refreshed = await response.ReadDataAsync<AuthResult>();

        Assert.False(string.IsNullOrWhiteSpace(refreshed.AccessToken));
        Assert.NotEqual(registration.RefreshToken, refreshed.RefreshToken);
    }

    [Fact]
    public async Task RefreshToken_WithRevokedToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var registration = await client.RegisterUserAsync();

        var first = await client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshRequest(registration.RefreshToken));
        first.EnsureSuccessStatusCode();

        var second = await client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshRequest(registration.RefreshToken));

        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
    }
}
