using System.Net.Http.Json;
using ORM.Frontend.Models;

namespace ORM.Frontend.Services;

public class ChefApiService
{
    private readonly HttpClient _httpClient;

    public ChefApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<LoginResponse>();
    }

    public async Task<List<Order>> GetPendingOrdersAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Order>>("api/chef/orders/pending") ?? new();
    }

    public async Task<Order?> GetOrderDetailsAsync(int orderId)
    {
        return await _httpClient.GetFromJsonAsync<Order>($"api/chef/orders/{orderId}");
    }

    public async Task<Order?> AcceptOrderAsync(int orderId, int chefUserId)
    {
        var response = await _httpClient.PostAsJsonAsync($"api/chef/orders/{orderId}/accept", chefUserId);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Order>();
    }

    public async Task<Order?> StartPreparingAsync(int orderId)
    {
        var response = await _httpClient.PostAsync($"api/chef/orders/{orderId}/start-preparing", null);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Order>();
    }

    public async Task<Order?> MarkAsReadyAsync(int orderId)
    {
        var response = await _httpClient.PostAsync($"api/chef/orders/{orderId}/mark-ready", null);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Order>();
    }

    public async Task<Order?> CancelOrderAsync(int orderId)
    {
        var response = await _httpClient.PostAsync($"api/chef/orders/{orderId}/cancel", null);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Order>();
    }

    public async Task<List<Table>> GetTablesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Table>>("api/tables") ?? new();
    }
}
