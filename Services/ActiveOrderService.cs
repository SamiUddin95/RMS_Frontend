using System.Text.Json;
using Microsoft.JSInterop;
using ORM.Frontend.Models;

namespace ORM.Frontend.Services;

public class ActiveOrderService
{
    private readonly IJSRuntime _js;
    private const string StorageKey = "activeOrders";
    private bool _loaded;

    public event Action? OnChange;

    private readonly List<ActiveOrderData> _activeOrders = new();

    public IReadOnlyList<ActiveOrderData> ActiveOrders => _activeOrders.AsReadOnly();

    public int? OrderId => _activeOrders.LastOrDefault()?.OrderId;
    public string? OrderNumber => _activeOrders.LastOrDefault()?.OrderNumber;
    public OrderStatus Status => _activeOrders.LastOrDefault()?.Status ?? OrderStatus.Pending;
    public bool HasActiveOrder => _activeOrders.Any();
    public int ActiveOrderCount => _activeOrders.Count;

    public ActiveOrderService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task AddActiveOrderAsync(int orderId, string orderNumber, OrderStatus status)
    {
        if (!_activeOrders.Any(o => o.OrderId == orderId))
        {
            _activeOrders.Add(new ActiveOrderData
            {
                OrderId = orderId,
                OrderNumber = orderNumber,
                Status = status
            });
        }

        await PersistAsync();
        OnChange?.Invoke();
    }

    public async Task UpdateStatusAsync(int orderId, OrderStatus status)
    {
        var order = _activeOrders.FirstOrDefault(o => o.OrderId == orderId);
        if (order == null) return;

        order.Status = status;

        if (status is OrderStatus.Served or OrderStatus.Completed or OrderStatus.Cancelled)
        {
            _activeOrders.Remove(order);
        }

        await PersistAsync();
        OnChange?.Invoke();
    }

    public async Task RemoveActiveOrderAsync(int orderId)
    {
        _activeOrders.RemoveAll(o => o.OrderId == orderId);
        await PersistAsync();
        OnChange?.Invoke();
    }

    public async Task ClearAsync()
    {
        _activeOrders.Clear();
        await _js.InvokeVoidAsync("localStorageHelper.removeItem", StorageKey);
        OnChange?.Invoke();
    }

    public async Task LoadAsync()
    {
        if (_loaded) return;
        _loaded = true;

        var json = await _js.InvokeAsync<string?>("localStorageHelper.getItem", StorageKey);
        if (string.IsNullOrEmpty(json)) return;

        try
        {
            var data = JsonSerializer.Deserialize<List<ActiveOrderData>>(json);
            if (data != null)
            {
                _activeOrders.Clear();
                _activeOrders.AddRange(data.Where(o => o.OrderId > 0));
                OnChange?.Invoke();
            }
        }
        catch
        {
            // ignore corrupted storage
        }
    }

    private async Task PersistAsync()
    {
        var json = JsonSerializer.Serialize(_activeOrders);
        await _js.InvokeVoidAsync("localStorageHelper.setItem", StorageKey, json);
    }

    public class ActiveOrderData
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public OrderStatus Status { get; set; }
    }
}
