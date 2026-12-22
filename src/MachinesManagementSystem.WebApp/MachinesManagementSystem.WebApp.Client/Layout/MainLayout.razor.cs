namespace MachinesManagementSystem.WebApp.Client.Layout;

public partial class MainLayout
{
    private bool _isDarkMode = true;

    private void OnThemeModeChanged(bool value)
    {
        _isDarkMode = !_isDarkMode;
    }
}