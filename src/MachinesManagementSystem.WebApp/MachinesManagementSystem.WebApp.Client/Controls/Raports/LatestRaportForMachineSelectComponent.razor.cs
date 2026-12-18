using MachinesManagementSystem.Shared.DTO.Machines;
using Microsoft.AspNetCore.Components;

namespace MachinesManagementSystem.WebApp.Client.Controls.Raports;

public partial class LatestRaportForMachineSelectComponent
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
            OnMachineValueChanged.InvokeAsync(_selectedMachine);
        }
    }
}