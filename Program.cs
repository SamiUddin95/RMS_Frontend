using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ORM.Frontend;
using ORM.Frontend.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<AuthHeaderHandler>();
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5236";
builder.Services.AddHttpClient("API", client => client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<AuthHeaderHandler>();
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"));
builder.Services.AddScoped<ApiService>();
builder.Services.AddScoped<ChefApiService>();
builder.Services.AddScoped<WaiterApiService>();
builder.Services.AddSingleton<CartService>();
builder.Services.AddSingleton<OrderNotificationService>();
builder.Services.AddSingleton<AuthStateService>();
builder.Services.AddScoped<ActiveOrderService>();
builder.Services.AddSingleton<CurrencyService>();
builder.Services.AddSingleton<RestaurantSettingsService>();

var app = builder.Build();
var authStateService = app.Services.GetRequiredService<AuthStateService>();
await authStateService.InitializeAsync();

await app.RunAsync();
