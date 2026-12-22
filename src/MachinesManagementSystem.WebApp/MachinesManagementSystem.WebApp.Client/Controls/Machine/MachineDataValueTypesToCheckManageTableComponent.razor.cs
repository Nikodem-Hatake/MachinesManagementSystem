using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.DTO.Machines;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MachinesManagementSystem.WebApp.Client.Controls.Machine;

public partial class MachineDataValueTypesToCheckManageTableComponent
{
    [Parameter]
    public EventCallback OnAddButtonClicked { get; set; }
    [Parameter]
    public EventCallback<MachineDataValueTypeToCheckResponse> OnDeleteButtonClicked { get; set; }
    private MachineResponse _selectedMachine = new()
    {
        MachineValueTypesToCheck = []
    };
    private MachineDataValueTypeToCheckResponse _selectedMachineDataValueTypeToCheck;
    private int _selectedRowNumber = -1;

    private async Task OnAddButtonClickedEvent()
    {
        await OnAddButtonClicked.InvokeAsync();
    }

    private async Task OnDeleteButtonClickedEvent()
    {
        if(_selectedMachineDataValueTypeToCheck is not null)
        {
            await OnDeleteButtonClicked.InvokeAsync(_selectedMachineDataValueTypeToCheck);
        }
    }

    private string SelectedRowClassFunc(MachineDataValueTypeToCheckResponse element, int rowNumber)
    {
        if(_selectedRowNumber == rowNumber)
        {
            _selectedRowNumber = -1;
            return string.Empty;
        }
        else if(_selectedMachineDataValueTypeToCheck is not null && _selectedMachineDataValueTypeToCheck
            .MachineDataValueTypeToCheckId == element.MachineDataValueTypeToCheckId)
        {
            _selectedRowNumber = rowNumber;
            return "selected";
        }

        return string.Empty;
    }

    public async Task SetSelectedMachine(MachineResponse machine)
    {
        if(machine is null)
        {
            _selectedMachine = new()
            {
                MachineValueTypesToCheck = []
            };
        }
        else
        {
            _selectedMachine = machine;
        }
        _selectedRowNumber = -1;
        _selectedMachineDataValueTypeToCheck = null;
        await InvokeAsync(StateHasChanged);
    }
}