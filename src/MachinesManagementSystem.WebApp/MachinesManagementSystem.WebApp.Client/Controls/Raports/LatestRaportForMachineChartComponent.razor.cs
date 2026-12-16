using ApexCharts;
using MachinesManagementSystem.Shared;
using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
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
    private ApexChartOptions<AggregatedMachineDataForDateTimeResponse> _chartOptions = new()
    {
        Title = new()
        {
            Text = "Latest raport"
        }
    };
    private List<AggregatedMachineDataForDateTimeResponse> _filteredAggregatedMachineDatas = [];
    private MachineDataValueTypeToCheckResponse _machineDataValueToFilterBy = new();
    private string _machineName = string.Empty;

    public async Task FilterChartValues(MachineDataValueTypeToCheckResponse machineDataValueType)
    {
        _machineDataValueToFilterBy = machineDataValueType;
        _filteredAggregatedMachineDatas = _aggregatedMachineDatas.AggregatedMachineDatasForDateTimes
            .Where(x => x.AggregatedMachineDatas.Any(x => x.MachineValueTypeToCheckId
                == machineDataValueType.MachineDataValueTypeToCheckId))
            .ToList();
        _chartOptions.Title.Text = $"Latest raport for {_machineName} {_machineDataValueToFilterBy
            .MachineDataValueTypeToCheckName}";
        await InvokeAsync(StateHasChanged);
        await _chart.UpdateSeriesAsync();
        await _chart.UpdateOptionsAsync(false, true, false);
    }

    public async Task UpdateChartValues(MachineResponse machine)
    {
        _machineName = machine.MachineName;
        try
        {
            var response = await webAPIService.SendAsync(HttpMethod.Get, $"/api/aggregatedMachineDatas/{
                machine.MachineId}/{DateTime.UtcNow.AddMinutes(-32).ToString(GlobalConstants.
                DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{AggregationDuration.twoMinutes}/15");
            response.EnsureSuccessStatusCode();
            _aggregatedMachineDatas = await response.Content.ReadFromJsonAsync
                <AggregatedMachineDatasForMachineResponse>();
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