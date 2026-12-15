namespace MachinesManagementSystem.WebApp.Client.Layout;

public partial class AppBarLayout
{
    private bool _isMenuOpened = false;

    private void ToggleMenu()
    {
        _isMenuOpened = !_isMenuOpened;
    }
}