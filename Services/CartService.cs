using ORM.Frontend.Models;

namespace ORM.Frontend.Services;

public class CartService
{
    private readonly List<CartItem> _items = new();
    private readonly RestaurantSettingsService _restaurantSettingsService;

    public CartService(RestaurantSettingsService restaurantSettingsService)
    {
        _restaurantSettingsService = restaurantSettingsService;
    }

    public event Action? OnChange;

    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

    public int ItemCount => _items.Sum(i => i.Quantity);

    public decimal TotalAmount => _items.Sum(i => i.TotalPrice);

    public decimal TaxRatePercent => _restaurantSettingsService.TaxRatePercent;

    public decimal TaxAmount => TotalAmount * _restaurantSettingsService.TaxRate;

    public decimal GrandTotal => TotalAmount + TaxAmount;

    public void AddItem(MenuItem menuItem, int quantity = 1, string? specialInstructions = null)
    {
        var existingItem = _items.FirstOrDefault(i => i.MenuItem.Id == menuItem.Id);
        
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
            if (!string.IsNullOrWhiteSpace(specialInstructions))
            {
                existingItem.SpecialInstructions = specialInstructions;
            }
        }
        else
        {
            _items.Add(new CartItem
            {
                MenuItem = menuItem,
                Quantity = quantity,
                SpecialInstructions = specialInstructions
            });
        }

        NotifyStateChanged();
    }

    public void UpdateQuantity(int menuItemId, int quantity)
    {
        var item = _items.FirstOrDefault(i => i.MenuItem.Id == menuItemId);
        if (item != null)
        {
            if (quantity <= 0)
            {
                _items.Remove(item);
            }
            else
            {
                item.Quantity = quantity;
            }
            NotifyStateChanged();
        }
    }

    public void RemoveItem(int menuItemId)
    {
        var item = _items.FirstOrDefault(i => i.MenuItem.Id == menuItemId);
        if (item != null)
        {
            _items.Remove(item);
            NotifyStateChanged();
        }
    }

    public void Clear()
    {
        _items.Clear();
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
