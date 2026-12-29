using EverAfter.Mobile.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace EverAfter.Mobile.Services;

public class WeddingTableService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public WeddingTableService(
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

    public async Task<List<WeddingTable>> GetTablesAsync(
        int weddingId)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Get,
            $"api/WeddingTables?weddingId={weddingId}");

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<List<WeddingTable>>()
            ?? new List<WeddingTable>();
    }

    public async Task<WeddingTable?> GetTableAsync(int id)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Get, $"api/WeddingTables/{id}");

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<WeddingTable>();
    }

    public async Task AddTableAsync(WeddingTable table)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Post, "api/WeddingTables");

        request.Content = JsonContent.Create(new
        {
            table.TableNumber,
            table.Capacity,
            table.WeddingID
        });

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                message, null, response.StatusCode);
        }
    }

    public async Task UpdateTableAsync(WeddingTable table)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Put,
            $"api/WeddingTables/{table.ID}");

        request.Content = JsonContent.Create(new
        {
            table.TableNumber,
            table.Capacity,
            table.WeddingID
        });

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                message, null, response.StatusCode);
        }
    }

    public async Task DeleteTableAsync(int id)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Delete,
            $"api/WeddingTables/{id}");

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                message, null, response.StatusCode);
        }
    }
}