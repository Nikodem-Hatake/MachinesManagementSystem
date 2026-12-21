using MachinesManagementSystem.Shared.DTO.Accounts;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MachinesManagementSystem.WebApp.Client.Services;

public class CustomAuthenticationStateProvider(IJSRuntime JSRuntime,
    IConfiguration configuration) : AuthenticationStateProvider
{
    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var JWTToken = await JSRuntime.InvokeAsync<string>("localStorage.getItem", "JWTToken");
            if(JWTToken is null)
            {
                return new(new(new ClaimsIdentity()));
            }
            return new(new(GetClaimsIdentity(JWTToken)));
        }
        catch(Exception)
        {
            return new(new(new ClaimsIdentity()));
        }
    }

    private ClaimsIdentity GetClaimsIdentity(string JWTToken)
    {
        var handler = new JwtSecurityTokenHandler();
        if(!handler.CanReadToken(JWTToken))
        {
            return new(claims: [], "jwt");
        }
        var claims = handler.ReadJwtToken(JWTToken).Claims;
        return new(claims, "jwt");
    }

    public async Task Logout()
    {
        using var client = new HttpClient();
        try
        {
            await client.SendAsync(new(HttpMethod.Post, $"{configuration
                .GetConnectionString("WebAPI")}/api/accounts/logout"));
        }
        catch(Exception)
        {

        }

        await JSRuntime.InvokeVoidAsync("localStorage.removeItem", "JWTToken");
        await JSRuntime.InvokeVoidAsync("localStorage.removeItem", "JWTTokenExpirationDate");
        await JSRuntime.InvokeVoidAsync("localStorage.removeItem", "JWTRefreshToken");
        NotifyAuthenticationStateChanged(Task.FromResult<AuthenticationState>(new(new(new ClaimsIdentity()))));
    }

    public async Task SaveAuthenticationResponseData(AuthenticationResponse authenticationResponse)
    {
        await JSRuntime.InvokeVoidAsync("localStorage.setItem", "JWTToken", authenticationResponse.JWTToken);
        await JSRuntime.InvokeVoidAsync("localStorage.setItem", "JWTTokenExpirationDate",
            authenticationResponse.JWTTokenExpirationDate.ToString());
        await JSRuntime.InvokeVoidAsync("localStorage.setItem", "JWTRefreshToken", authenticationResponse.JWTRefreshToken);
        var identity = GetClaimsIdentity(authenticationResponse.JWTToken);
        var user = new ClaimsPrincipal(identity);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }
}