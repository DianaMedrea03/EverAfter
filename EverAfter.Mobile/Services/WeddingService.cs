using EverAfter.Mobile.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace EverAfter.Mobile.Services;

public class WeddingService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public WeddingService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(
        HttpMethod method, string url)
    {
        var token = await _authService.GetTokenAsync();

        if (string.IsNullOrEmpty(token))
        {
            throw new UnauthorizedAccessException(
                "Sesiunea a expirat. Autentificați-vă din nou.");
        }

        var request = new HttpRequestMessage(method, url);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return request;
    }

    public async Task<List<Wedding>> GetWeddingsAsync()
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Get, "api/Weddings");

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<List<Wedding>>()
            ?? new List<Wedding>();
    }

    public async Task<Wedding?> GetWeddingAsync(int id)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Get, $"api/Weddings/{id}");

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<Wedding>();
    }

    public async Task AddWeddingAsync(Wedding wedding)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Post, "api/Weddings");

        request.Content = JsonContent.Create(new
        {
            wedding.BrideName,
            wedding.GroomName,
            wedding.WeddingDate,
            wedding.Budget,
            wedding.LocationID
        });

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                message, null, response.StatusCode);
        }
    }

    public async Task UpdateWeddingAsync(Wedding wedding)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Put, $"api/Weddings/{wedding.ID}");

        request.Content = JsonContent.Create(new
        {
            wedding.BrideName,
            wedding.GroomName,
            wedding.WeddingDate,
            wedding.Budget,
            wedding.LocationID
        });

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                message, null, response.StatusCode);
        }
    }

    public async Task DeleteWeddingAsync(int id)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Delete, $"api/Weddings/{id}");

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                message, null, response.StatusCode);
        }
    }
}