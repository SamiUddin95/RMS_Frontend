using Microsoft.AspNetCore.SignalR.Client;
using ORM.Frontend.Models;

namespace ORM.Frontend.Services;

public class OrderNotificationService : IAsyncDisposable
{
    private HubConnection? _hubConnection;
    
    public event Action<int, OrderStatus, string>? OrderStatusChanged;
    public event Action<int, OrderStatus, string>? OrderUpdated;
    public event Action<int, string>? NewOrderReceived;
    public event Action<int>? OrderCancelled;

    public bool IsConnected => _hubConnection?.State == HubConnectionState.Connected;

    public async Task StartAsync(string hubUrl)
    {
        if (_hubConnection != null)
        {
            if (_hubConnection.State == HubConnectionState.Disconnected)
            {
                await _hubConnection.StartAsync();
            }
            return;
        }

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(hubUrl)
            .WithAutomaticReconnect()
            .Build();

        _hubConnection.On<int, OrderStatus, string>("OrderStatusChanged", (orderId, status, orderNumber) =>
        {
            Console.WriteLine($"[SignalR] OrderStatusChanged: {orderId}, {status}, {orderNumber}");
            OrderStatusChanged?.Invoke(orderId, status, orderNumber);
        });

        _hubConnection.On<int, OrderStatus, string>("ReceiveOrderUpdate", (orderId, status, orderNumber) =>
        {
            Console.WriteLine($"[SignalR] ReceiveOrderUpdate: {orderId}, {status}, {orderNumber}");
            OrderUpdated?.Invoke(orderId, status, orderNumber);
        });

        _hubConnection.On<int, string>("ReceiveNewOrder", (orderId, orderNumber) =>
        {
            Console.WriteLine($"[SignalR] ReceiveNewOrder: {orderId}, {orderNumber}");
            NewOrderReceived?.Invoke(orderId, orderNumber);
        });

        _hubConnection.On<int>("OrderCancelled", (orderId) =>
        {
            Console.WriteLine($"[SignalR] OrderCancelled: {orderId}");
            OrderCancelled?.Invoke(orderId);
        });

        _hubConnection.Reconnecting += error =>
        {
            Console.WriteLine($"[SignalR] Connection lost. Reconnecting...");
            return Task.CompletedTask;
        };

        _hubConnection.Reconnected += connectionId =>
        {
            Console.WriteLine($"[SignalR] Reconnected. Connection ID: {connectionId}");
            return Task.CompletedTask;
        };

        _hubConnection.Closed += error =>
        {
            Console.WriteLine($"[SignalR] Connection closed: {error?.Message}");
            return Task.CompletedTask;
        };

        await _hubConnection.StartAsync();
        Console.WriteLine($"[SignalR] Connected to {hubUrl}");
    }

    public async ValueTask DisposeAsync()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.DisposeAsync();
        }
    }
}
