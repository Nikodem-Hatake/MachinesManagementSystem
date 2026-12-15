namespace MachinesManagementSystem.WebApp.Client.Pages;

public partial class Home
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