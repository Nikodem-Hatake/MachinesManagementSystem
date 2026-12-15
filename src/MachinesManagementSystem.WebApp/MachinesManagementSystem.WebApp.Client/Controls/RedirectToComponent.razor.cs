using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MachinesManagementSystem.WebApp.Client.Controls;

public partial class RedirectToComponent(NavigationManager navigationManager, ISnackbar snackbar)
{
    [Parameter]
    public string Page { get; set; }

    protected override void OnParametersSet()
    {
        navigationManager.NavigateTo(Page);
    }
}