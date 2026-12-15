using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.AspNetCore.Components;

namespace MachinesManagementSystem.WebApp.Client.Controls.Raports;

public partial class LatestRaportForMachineSelectComponent
{
    [Parameter]
    public List<MachineResponse> Machines { get; set; } = [];
    [Parameter]
    public EventCallback<MachineDataValueType> OnFilterByMachineDataValueTypeChanged { get; set; }
    [Parameter]
    public EventCallback<MachineResponse> OnMachineValueChanged { get; set; }
}