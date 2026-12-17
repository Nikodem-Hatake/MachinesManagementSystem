using Microsoft.AspNetCore.Components;

namespace MachinesManagementSystem.WebApp.Client.Controls.Home;

public partial class PageSelectComponent
{
    [Parameter]
    public string Icon { get; set; }
    [Parameter]
    public string Link { get; set; }
    [Parameter]
    public string Title { get; set; }
}