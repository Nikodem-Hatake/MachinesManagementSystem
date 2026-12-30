using MachinesManagementSystem.Shared.DTO.Accounts;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Net;

namespace MachinesManagementSystem.WebApp.Client.Services;

public class WebAPIService(IJSRuntime JSRuntime, IConfiguration configuration,
    AuthenticationStateProvider authenticationStateProvider) : IWebAPIService
{
    private SemaphoreSlim _semaphore = new(1, 1);

    private async Task GenerateNewJWTToken()
    {
        var JWTTokenRequest = new JWTTokenRequest()
        {
            JWTRefreshToken = await JSRuntime.InvokeAsync<string>("localStorage.getItem", "JWTRefreshToken"),
            JWTToken = await JSRuntime.InvokeAsync<string>("localStorage.getItem", "JWTToken")
        };
        if(string.IsNullOrWhiteSpace(JWTTokenRequest.JWTToken)
            || string.IsNullOrWhiteSpace(JWTTokenRequest.JWTRefreshToken))
        {
            return;
        }

        using var client = new HttpClient();
        var response = await client.PostAsJsonAsync($"{configuration.GetConnectionString
            ("WebAPI")}/api/accounts/GenerateJWTToken", JWTTokenRequest);
        if(response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await ((CustomAuthenticationStateProvider)authenticationStateProvider).Logout();
        }
        response.EnsureSuccessStatusCode();

        var authenticationResponse = await response.Content.ReadFromJsonAsync<AuthenticationResponse>();
        await JSRuntime.InvokeVoidAsync("localStorage.setItem", "JWTToken", authenticationResponse.JWTToken);
        await JSRuntime.InvokeVoidAsync("localStorage.setItem", "JWTTokenExpirationDate",
            authenticationResponse.JWTTokenExpirationDate.ToString());
        await JSRuntime.InvokeVoidAsync("localStorage.setItem", "JWTRefreshToken",
            authenticationResponse.JWTRefreshToken);
    }

    public async Task<string> GetJWTToken()
    {
        await _semaphore.WaitAsync();

        try
        {
            if(await IsJWTTokenExpired())
            {
                await GenerateNewJWTToken();
            }

            var JWTToken = await JSRuntime.InvokeAsync<string>("localStorage.getItem", "JWTToken");
            _semaphore.Release();
            return JWTToken;
        }
        catch(Exception e)
        {
            _semaphore.Release();
            throw e;
        }
    }

    private async Task GetNewJWTToken()
    {
        await _semaphore.WaitAsync();

        try
        {
            await GenerateNewJWTToken();
        }
        catch(Exception e)
        {
            _semaphore.Release();
            throw e;
        }

        _semaphore.Release();
    }

    public async Task<bool> IsJWTTokenExpired()
    {
        if(!DateTime.TryParse(await JSRuntime.InvokeAsync<string>
            ("localStorage.getItem", "JWTTokenExpirationDate"), out var expirationDate))
        {
            return true;
        }

        return expirationDate < DateTime.UtcNow.AddMinutes(1);
    }

    public async Task<HttpResponseMessage> SendAsync(HttpMethod httpMethod, string endpoint)
    {
        if(await IsJWTTokenExpired())
        {
            await GetNewJWTToken();
        }

        var request = new HttpRequestMessage(httpMethod, configuration.GetConnectionString("WebAPI") + endpoint);
        await SetAuthorizationHeader(request);

        using var client = new HttpClient();
        return await client.SendAsync(request);
    }

    public async Task<HttpResponseMessage> SendAsync<T>(HttpMethod httpMethod, string endpoint, T value)
    {
        if(await IsJWTTokenExpired())
        {
            await GetNewJWTToken();
        }

        var request = new HttpRequestMessage(httpMethod, configuration.GetConnectionString("WebAPI") + endpoint)
        {
            Content = JsonContent.Create(value)
        };
        await SetAuthorizationHeader(request);

        using var client = new HttpClient();
        return await client.SendAsync(request);
    }

    public async Task<HttpResponseMessage> SendAsyncWithoutAuthorizationHeader<T>
        (HttpMethod httpMethod, string endpoint, T value)
    {
        var request = new HttpRequestMessage(httpMethod, configuration.GetConnectionString("WebAPI") + endpoint)
        {
            Content = JsonContent.Create(value)
        };

        using var client = new HttpClient();
        return await client.SendAsync(request);
    }

    private async Task SetAuthorizationHeader(HttpRequestMessage request)
    {
        request.Headers.Authorization = new("Bearer", await JSRuntime.InvokeAsync<string>
            ("localStorage.getItem", "JWTToken"));
    }
}