using MachinesManagementSystem.Shared.DTO.Machines;
using Microsoft.AspNetCore.Components;

namespace MachinesManagementSystem.WebApp.Client.Controls.Machine;

public partial class MachineSelectComponent
{
    [Parameter]
    public List<MachineResponse> Machines { get; set; } = [];
    [Parameter]
    public EventCallback<MachineResponse> OnMachineValueChanged { get; set; }
    private MachineResponse _selectedMachine;
    private MachineResponse _selectedMachineAccessor
    {
        get => _selectedMachine;
        set
        {
            _selectedMachine = value;
            if(_selectedMachine is not null)
            {
                OnMachineValueChanged.InvokeAsync(_selectedMachine);
            }
        }
    }

    public async Task SetMachine(MachineResponse machine)
    {
        _selectedMachineAccessor = machine;
        await InvokeAsync(StateHasChanged);
    }

    public async Task SetMachineName(MachineResponse machine)
    {
        var machineToUpdateName = Machines.FirstOrDefault(x => x.MachineId == machine.MachineId);
        if(machineToUpdateName is null)
        {
            return;
        }

        machineToUpdateName.MachineName = machine.MachineName;
        await InvokeAsync(StateHasChanged);
    }
}