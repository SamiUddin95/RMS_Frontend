using System.Net.Http.Json;
using ORM.Frontend.Models;

namespace ORM.Frontend.Services;

public class WaiterApiService
{
    private readonly HttpClient _httpClient;

    public WaiterApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Order>> GetReadyOrdersAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Order>>("api/waiter/ready-orders") ?? new List<Order>();
    }

    public async Task<Order?> GetOrderDetailsAsync(int orderId)
    {
        return await _httpClient.GetFromJsonAsync<Order>($"api/waiter/orders/{orderId}");
    }

    public async Task<Order?> MarkAsServedAsync(int orderId, int waiterUserId)
    {
        var response = await _httpClient.PostAsJsonAsync($"api/waiter/orders/{orderId}/mark-served", waiterUserId);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Order>();
    }

    public async Task<List<Order>> SearchOrdersAsync(string searchTerm)
    {
        return await _httpClient.GetFromJsonAsync<List<Order>>($"api/waiter/search?searchTerm={searchTerm}") ?? new List<Order>();
    }
}
