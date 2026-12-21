using Microsoft.AspNetCore.Components;

namespace MachinesManagementSystem.WebApp.Client.Controls.Machine;

public partial class MachineManageButtonsComponent
{
    [Parameter]
    public EventCallback OnMachineAddButtonClicked { get; set; }
    [Parameter]
    public EventCallback OnMachineDeleteButtonClicked { get; set; }
    [Parameter]
    public EventCallback OnMachineEditButtonClicked { get; set; }
}