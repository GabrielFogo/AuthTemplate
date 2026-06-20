using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace AuthTemplate.Integration;

public static class ApiTestExtensions
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public static async Task<T> ReadDataAsync<T>(this HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        var envelope = JsonSerializer.Deserialize<ApiSuccess<T>>(content, SerializerOptions);

        return envelope is null
            ? throw new InvalidOperationException($"Unable to deserialize response body: {content}")
            : envelope.Data;
    }

    public static async Task<AuthResult> RegisterUserAsync(this HttpClient client, string? email = null)
    {
        var request = new RegisterRequest(
            email ?? $"user-{Guid.NewGuid():N}@authtemplate.local",
            $"user{Guid.NewGuid():N}"[..16],
            "Str0ng#Password1",
            "Test",
            "User");

        var response = await client.PostAsJsonAsync("/api/auth/register", request);
        response.EnsureSuccessStatusCode();

        return await response.ReadDataAsync<AuthResult>();
    }

    public static async Task<AuthResult> LoginAsync(this HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        response.EnsureSuccessStatusCode();

        return await response.ReadDataAsync<AuthResult>();
    }

    public static void Authorize(this HttpClient client, string accessToken)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }
}
