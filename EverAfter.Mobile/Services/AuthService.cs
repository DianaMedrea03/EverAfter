using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EverAfter.Mobile.Models;
using Microsoft.Maui.Storage;

namespace EverAfter.Mobile.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> LoginAsync(
        string email, string password)
    {
        var loginInput = new LoginInput
        {
            Email = email.Trim(),
            Password = password
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/Auth/login", loginInput);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<LoginResponse>();

        if (result == null ||
            string.IsNullOrWhiteSpace(result.AccessToken))
        {
            return false;
        }

        await SecureStorage.Default.SetAsync(
            "AccessToken", result.AccessToken);

        var expiration = DateTimeOffset.UtcNow
            .AddSeconds(result.ExpiresIn);

        await SecureStorage.Default.SetAsync(
            "TokenExpiration",
            expiration.ToUnixTimeSeconds().ToString());

        return true;
    }

    public async Task<string?> GetTokenAsync()
    {
        var expiration = await SecureStorage.Default
            .GetAsync("TokenExpiration");

        if (!long.TryParse(expiration, out long expirationTime) ||
            DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= expirationTime)
        {
            Logout();
            return null;
        }

        return await SecureStorage.Default
            .GetAsync("AccessToken");
    }

    public async Task<bool> IsLoggedInAsync()
    {
        var token = await GetTokenAsync();

        return !string.IsNullOrWhiteSpace(token);
    }

    public async Task<UserProfile> GetProfileAsync()
    {
        var token = await GetTokenAsync();

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new UnauthorizedAccessException();
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Get, "api/Auth/me");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response =
            await _httpClient.SendAsync(request);

        if (response.StatusCode == HttpStatusCode.Unauthorized ||
            response.StatusCode == HttpStatusCode.Forbidden)
        {
            Logout();
            throw new UnauthorizedAccessException();
        }

        response.EnsureSuccessStatusCode();

        var profile = await response.Content
            .ReadFromJsonAsync<UserProfile>();

        return profile ?? throw new InvalidOperationException(
            "Profilul utilizatorului nu a putut fi încărcat.");
    }

    public void Logout()
    {
        SecureStorage.Default.Remove("AccessToken");
        SecureStorage.Default.Remove("TokenExpiration");
    }
}