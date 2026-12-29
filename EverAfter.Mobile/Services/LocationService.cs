using System.Net.Http.Headers;
using System.Net.Http.Json;
using Location = EverAfter.Mobile.Models.Location;

namespace EverAfter.Mobile.Services;

public class LocationService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public LocationService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(
        string url)
    {
        var token = await _authService.GetTokenAsync();

        if (string.IsNullOrEmpty(token))
        {
            throw new UnauthorizedAccessException(
                "Sesiunea a expirat. Autentificați-vă din nou.");
        }

        var request = new HttpRequestMessage(HttpMethod.Get, url);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return request;
    }

    public async Task<List<Location>> GetLocationsAsync()
    {
        using var request = await CreateRequestAsync(
            "api/Locations");

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<List<Location>>()
            ?? new List<Location>();
    }

    public async Task<Location?> GetLocationAsync(int id)
    {
        using var request = await CreateRequestAsync(
            $"api/Locations/{id}");

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<Location>();
    }
}