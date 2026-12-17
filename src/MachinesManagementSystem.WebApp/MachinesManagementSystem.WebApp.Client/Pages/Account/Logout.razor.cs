using MachinesManagementSystem.WebApp.Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace MachinesManagementSystem.WebApp.Client.Pages.Account;

public partial class Logout(AuthenticationStateProvider authenticationStateProvider,
    NavigationManager navigationManager)
{
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await ((CustomAuthenticationStateProvider)authenticationStateProvider).Logout();
        navigationManager.NavigateTo("/");
    }
}