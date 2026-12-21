using MachinesManagementSystem.Shared.DTO.Machines;

namespace MachinesManagementSystem.WebApp.Client.Controls.Machine;

public partial class MachineInformationsComponent
{
    private MachineResponse _machine;

    public async Task SetMachine(MachineResponse machine)
    {
        _machine = machine;
        await InvokeAsync(StateHasChanged);
    }
}