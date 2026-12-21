namespace MachinesManagementSystem.WebApp.Client.Pages.Account;

public partial class Register
{
    private bool _isFirstRender = false;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if(!firstRender)
        {
            return;
        }

        _isFirstRender = true;
        StateHasChanged();
    }
}