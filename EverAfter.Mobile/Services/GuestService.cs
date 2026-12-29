using EverAfter.Mobile.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace EverAfter.Mobile.Services;

public class GuestService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public GuestService(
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

    public async Task<List<Guest>> GetGuestsAsync(int weddingId)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Get,
            $"api/Guests?weddingId={weddingId}");

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<List<Guest>>()
            ?? new List<Guest>();
    }

    public async Task<Guest?> GetGuestAsync(int id)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Get, $"api/Guests/{id}");

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<Guest>();
    }

    public async Task AddGuestAsync(Guest guest)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Post, "api/Guests");

        request.Content = JsonContent.Create(new
        {
            guest.FullName,
            guest.Phone,
            guest.ConfirmationStatus,
            guest.MenuType,
            guest.WeddingID,
            guest.WeddingTableID
        });

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                message, null, response.StatusCode);
        }
    }

    public async Task UpdateGuestAsync(Guest guest)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Put, $"api/Guests/{guest.ID}");

        request.Content = JsonContent.Create(new
        {
            guest.FullName,
            guest.Phone,
            guest.ConfirmationStatus,
            guest.MenuType,
            guest.WeddingID,
            guest.WeddingTableID
        });

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                message, null, response.StatusCode);
        }
    }

    public async Task DeleteGuestAsync(int id)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Delete, $"api/Guests/{id}");

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                message, null, response.StatusCode);
        }
    }
}