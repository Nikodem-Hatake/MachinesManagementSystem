using MachinesManagementSystem.Shared.DTO.Accounts;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.JSInterop;
using MudBlazor;
using System.Text.Json;

namespace MachinesManagementSystem.WebApp.Client.Services;

public class WebAPIService(IJSRuntime JSRuntime, IConfiguration configuration) : IWebAPIService
{
    private JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task GetNewJWTToken()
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
        response.EnsureSuccessStatusCode();

        var authenticationResponse = JsonSerializer.Deserialize<AuthenticationResponse>
            (await response.Content.ReadAsStringAsync(), _jsonSerializerOptions);
        await JSRuntime.InvokeVoidAsync("localStorage.setItem", "JWTToken", authenticationResponse.JWTToken);
        await JSRuntime.InvokeVoidAsync("localStorage.setItem", "JWTTokenExpirationDate",
            authenticationResponse.JWTTokenExpirationDate.ToString());
        await JSRuntime.InvokeVoidAsync("localStorage.setItem", "JWTRefreshToken", 
            authenticationResponse.JWTRefreshToken);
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