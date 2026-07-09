namespace ORM.Frontend.Services;

public class CurrencyService
{
    public string Symbol { get; private set; } = "$";
    public string Code { get; private set; } = "USD";
    public string Name { get; private set; } = "US Dollar";

    public void SetCurrency(string symbol, string code, string name)
    {
        Symbol = symbol;
        Code = code;
        Name = name;
    }

    public string FormatCurrency(decimal amount)
    {
        return $"{Symbol}{amount:N2}";
    }
}
