using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.DTO.Machines;

namespace MachinesManagementSystem.WebApp.Client.Controls.Raports;

public partial class LatestRaportForMachineTableComponent
{
    private AggregatedMachineDatasForMachineResponse _aggregatedMachineDatas = new()
    {
        AggregatedMachineDatasForDateTimes = []
    };
    private MachineResponse _selectedMachine = new()
    {
        MachineName = string.Empty,
        MachineValueTypesToCheck = []
    };

    public async Task UpdateTableValues(AggregatedMachineDatasForMachineResponse aggregatedMachineDatas,
        MachineResponse machine)
    {
        _aggregatedMachineDatas = aggregatedMachineDatas;
        _selectedMachine = machine;
        await InvokeAsync(StateHasChanged);
    }
}