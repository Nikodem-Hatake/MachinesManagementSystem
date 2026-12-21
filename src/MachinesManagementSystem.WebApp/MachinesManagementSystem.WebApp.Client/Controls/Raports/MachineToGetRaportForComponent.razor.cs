using MachinesManagementSystem.Shared.DTO.Machines;

namespace MachinesManagementSystem.WebApp.Client.Controls.Raports;

public partial class MachineToGetRaportForComponent
{
    private MachineResponse _machine;

    public async Task SetMachine(MachineResponse machine)
    {
        _machine = machine;
        await InvokeAsync(StateHasChanged);
    }
}