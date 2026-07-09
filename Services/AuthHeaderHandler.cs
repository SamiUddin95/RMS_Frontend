using System.Net.Http.Headers;
using Microsoft.JSInterop;

namespace ORM.Frontend.Services;

public class AuthHeaderHandler : DelegatingHandler
{
    private readonly IJSRuntime _js;

    public AuthHeaderHandler(IJSRuntime js)
    {
        _js = js;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            string? token = _js is IJSInProcessRuntime sync
                ? sync.Invoke<string?>("localStorageHelper.getItem", "authToken")
                : await _js.InvokeAsync<string?>("localStorageHelper.getItem", "authToken");

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
        catch
        {
            // If token retrieval fails, proceed without auth header.
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
