using System.Net.Http.Json;
using ORM.Frontend.Models;

namespace ORM.Frontend.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<MenuItem>> GetMenuItemsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<MenuItem>>("api/menuitems") ?? new();
    }

    public async Task<MenuItem?> GetMenuItemByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<MenuItem>($"api/menuitems/{id}");
    }

    public async Task<List<string>> GetCategoriesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<string>>("api/menuitems/categories") ?? new();
    }

    public async Task<Order> CreateOrderAsync(CreateOrder order)
    {
        var response = await _httpClient.PostAsJsonAsync("api/orders", order);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Order>() ?? throw new Exception("Failed to create order");
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Order>($"api/orders/{id}");
    }

    public async Task<Order?> GetOrderByOrderNumberAsync(string orderNumber)
    {
        return await _httpClient.GetFromJsonAsync<Order>($"api/orders/number/{orderNumber}");
    }

    public async Task<List<Order>> GetOrdersByTableNumberAsync(string tableNumber)
    {
        return await _httpClient.GetFromJsonAsync<List<Order>>($"api/orders/table/{tableNumber}") ?? new();
    }

    public async Task<bool> CancelOrderAsync(int orderId)
    {
        var response = await _httpClient.DeleteAsync($"api/orders/{orderId}");
        return response.IsSuccessStatusCode;
    }

    public async Task<Review> CreateReviewAsync(CreateReview review)
    {
        var response = await _httpClient.PostAsJsonAsync("api/reviews", review);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Review>() ?? throw new Exception("Failed to create review");
    }
}
