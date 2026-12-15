using ApexCharts;
using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System.Net;

namespace MachinesManagementSystem.WebApp.Client.Controls.Raports;

public partial class LatestRaportForMachineChartComponent(IWebAPIService webAPIService,
    ISnackbar snackbar, NavigationManager navigationManager)
{
    private AggregatedMachineDatasForMachineResponse _aggregatedMachineDatas = new()
    {
        AggregatedMachineDatasForDateTimes = []
    };
    private ApexChart<AggregatedMachineDataForDateTimeResponse> _chart;
    private List<AggregatedMachineDataForDateTimeResponse> _filteredAggregatedMachineDatas = [];
    private MachineDataValueType _machineDataValueToFilterBy = MachineDataValueType.temperature;

    public async Task FilterChartValues(MachineDataValueType machineDataValueType)
    {
        _machineDataValueToFilterBy = machineDataValueType;
        _filteredAggregatedMachineDatas = _aggregatedMachineDatas.AggregatedMachineDatasForDateTimes
            .Where(x => x.AggregatedMachineDatas.Any(x => x.AggregatedMachineDataValueType
                == machineDataValueType))
            .ToList();
        await InvokeAsync(StateHasChanged);
        await _chart.UpdateSeriesAsync();
    }

    public async Task UpdateChartValues(MachineResponse machine)
    {
        try
        {
            var response = await webAPIService.SendAsync(HttpMethod.Get, 
                $"/api/aggregatedMachineDatas/latest/{machine.MachineId}");
            response.EnsureSuccessStatusCode();
            _aggregatedMachineDatas = await response.Content.ReadFromJsonAsync
                <AggregatedMachineDatasForMachineResponse>();
            await FilterChartValues(_machineDataValueToFilterBy);
        }
        catch(HttpRequestException e)
        {
            if(e.StatusCode is null)
            {
                snackbar.Add("Server is unavailable, try again later.", Severity.Warning);
            }
            else if(e.StatusCode == HttpStatusCode.Unauthorized)
            {
                navigationManager.NavigateTo("/login");
                return;
            }
            else
            {
                snackbar.Add($"Server responded with HTTP status code: {e.StatusCode}", Severity.Error);
            }
        }
        catch(Exception e)
        {
            snackbar.Add($"Unexpected error has occured: {e.Message}", Severity.Error);
        }
    }
}