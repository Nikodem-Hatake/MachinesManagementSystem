using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MachinesManagementSystem.WebApp.Client.Controls.Machine;

public partial class MachineConnectionStatusTextComponent
{
    [Parameter]
    public MachineResponse Machine { get; set; }

    private Color GetCorrectTextColor()
    {
        return Machine.MachineConnectionStatus switch
        {
            ConnectionStatus.connected => Color.Success,
            ConnectionStatus.disconnected => Color.Warning,
            _ => Color.Error
        };
    }
}