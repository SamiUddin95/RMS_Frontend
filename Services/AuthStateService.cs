using Microsoft.JSInterop;
using ORM.Frontend.Models;
using System.Net.Http.Json;

namespace ORM.Frontend.Services;

public class AuthStateService
{
    private readonly IJSRuntime _js;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly CurrencyService _currencyService;
    private readonly RestaurantSettingsService _restaurantSettingsService;

    public AuthStateService(IJSRuntime js, IHttpClientFactory httpClientFactory, CurrencyService currencyService, RestaurantSettingsService restaurantSettingsService)
    {
        _js = js;
        _httpClientFactory = httpClientFactory;
        _currencyService = currencyService;
        _restaurantSettingsService = restaurantSettingsService;
    }

    public event Action? OnChange;
    
    public User? CurrentUser { get; private set; }
    public string? Token { get; private set; }
    public bool IsAuthenticated => CurrentUser != null;
    public bool IsChef => CurrentUser?.Role == "Chef";
    public bool IsWaiter => CurrentUser?.Role == "Waiter";
    public int UserId => CurrentUser?.Id ?? 0;
    public string? Username => CurrentUser?.Username;
    public string? FullName => CurrentUser?.FullName;
    public string? Role => CurrentUser?.Role;

    public void SetUser(LoginResponse response)
    {
        CurrentUser = new User
        {
            Id = response.UserId,
            Username = response.Username,
            FullName = response.FullName,
            Role = response.Role
        };
        Token = response.Token;
        _ = PersistAuthDataAsync(response);
        NotifyStateChanged();
    }

    public void SetUser(int userId, string username, string fullName, string role)
    {
        CurrentUser = new User
        {
            Id = userId,
            Username = username,
            FullName = fullName,
            Role = role
        };
        NotifyStateChanged();
    }

    public void Logout()
    {
        CurrentUser = null;
        Token = null;
        _ = RemoveAuthDataAsync();
        NotifyStateChanged();
    }

    public async Task InitializeAsync()
    {
        try
        {
            var token = await _js.InvokeAsync<string>("localStorage.getItem", "authToken");
            var userData = await _js.InvokeAsync<string>("localStorage.getItem", "userData");
            
            if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(userData))
            {
                Token = token;
                var user = System.Text.Json.JsonSerializer.Deserialize<User>(userData);
                if (user != null)
                {
                    CurrentUser = user;
                }
                NotifyStateChanged();
            }

            // Load default currency
            try
            {
                var http = _httpClientFactory.CreateClient("API");
                var response = await http.GetAsync("api/settings/currency/default");
                if (response.IsSuccessStatusCode)
                {
                    var currency = await response.Content.ReadFromJsonAsync<CurrencyDto>();
                    if (currency != null)
                    {
                        _currencyService.SetCurrency(currency.Symbol, currency.Code, currency.Name);
                    }
                }
            }
            catch { /* ignore currency loading errors */ }

            // Load restaurant settings (name, description, tax rate)
            try
            {
                var http = _httpClientFactory.CreateClient("API");
                var response = await http.GetAsync("api/settings/restaurant");
                if (response.IsSuccessStatusCode)
                {
                    var settings = await response.Content.ReadFromJsonAsync<RestaurantSettingsDto>();
                    if (settings != null)
                    {
                        _restaurantSettingsService.SetSettings(settings.Name, settings.Description, settings.TaxRatePercent);
                    }
                }
            }
            catch { /* ignore restaurant settings loading errors */ }
        }
        catch { /* ignore storage errors */ }
    }

    private async Task PersistAuthDataAsync(LoginResponse response)
    {
        try
        {
            await _js.InvokeVoidAsync("localStorage.setItem", "authToken", response.Token);
            var userData = new User
            {
                Id = response.UserId,
                Username = response.Username,
                FullName = response.FullName,
                Role = response.Role
            };
            var json = System.Text.Json.JsonSerializer.Serialize(userData);
            await _js.InvokeVoidAsync("localStorage.setItem", "userData", json);
        }
        catch { /* ignore storage errors */ }
    }

    private async Task RemoveAuthDataAsync()
    {
        try
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
            await _js.InvokeVoidAsync("localStorage.removeItem", "userData");
        }
        catch { /* ignore storage errors */ }
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}

public class CurrencyDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class RestaurantSettingsDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal TaxRatePercent { get; set; }
}
