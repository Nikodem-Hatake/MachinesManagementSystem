using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MachinesManagementSystem.WebApp.Client.Controls.Raports;

public partial class LatestRaportForMachineSelectComponent
{
    [Parameter]
    public List<MachineResponse> Machines { get; set; } = [];
    [Parameter]
    public EventCallback<MachineDataValueTypeToCheckResponse> OnFilterByMachineDataValueTypeChanged { get; set; }
    [Parameter]
    public EventCallback<MachineResponse> OnMachineValueChanged { get; set; }
    private MachineResponse _selectedMachine;
    private MachineResponse _selectedMachineAccessor
    {
        get => _selectedMachine;
        set
        {
            _selectedMachine = value;
            _selectedValueTypeAccessor = null;
            OnMachineValueChanged.InvokeAsync(_selectedMachine);
        }
    }
    private MachineDataValueTypeToCheckResponse? _selectedValueType;
    private MachineDataValueTypeToCheckResponse? _selectedValueTypeAccessor
    {
        get => _selectedValueType;
        set
        {
            _selectedValueType = value;
            if(_selectedValueType is not null)
            {
                OnFilterByMachineDataValueTypeChanged.InvokeAsync(_selectedValueType);
            }
        }
    }
}