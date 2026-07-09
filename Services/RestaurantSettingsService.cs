namespace ORM.Frontend.Services;

public class RestaurantSettingsService
{
    public string Name { get; private set; } = "OrderFlow";
    public string Description { get; private set; } = string.Empty;
    public decimal TaxRatePercent { get; private set; } = 10m;

    public decimal TaxRate => TaxRatePercent / 100m;

    public event Action? OnChange;

    public void SetSettings(string name, string description, decimal taxRatePercent)
    {
        Name = name;
        Description = description;
        TaxRatePercent = taxRatePercent;
        OnChange?.Invoke();
    }
}
