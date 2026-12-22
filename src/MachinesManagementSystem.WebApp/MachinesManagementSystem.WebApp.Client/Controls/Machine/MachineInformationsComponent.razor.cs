using MachinesManagementSystem.Shared.DTO.Machines;

namespace MachinesManagementSystem.WebApp.Client.Controls.Machine;

public partial class MachineInformationsComponent
{
    private MachineResponse _machine = new()
    {
        MachineId = Guid.Empty,
        MachineValueTypesToCheck = []
    };

    public async Task SetMachine(MachineResponse machine)
    {
        if(machine is null)
        {
            _machine = new()
            {
                MachineId = Guid.Empty,
                MachineValueTypesToCheck = []
            };
        }
        else
        {
            _machine = machine;
        }
        await InvokeAsync(StateHasChanged);
    }
}