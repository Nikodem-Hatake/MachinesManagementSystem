using MachinesManagementSystem.Shared;
using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using MachinesManagementSystem.Shared.HubClients;
using MachinesManagementSystem.WebApp.Client.Controls.Raports;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;
using MudBlazor;
using System.Net;
using System.Reflection.PortableExecutable;

namespace MachinesManagementSystem.WebApp.Client.Pages.Raports;

public partial class LatestRaports(IWebAPIService webAPIService, ISnackbar snackbar, 
    IConfiguration configuration, IJSRuntime JSRuntime, NavigationManager navigationManager)
{
    private AggregatedMachineDatasForMachineResponse _aggregatedMachineDatas = new()
    {
        AggregatedMachineDatasForDateTimes = [],
        MachineId = Guid.Empty
    };
    private LatestRaportForMachineChartComponent _chartComponent;
    private HubConnection _hubConnection;
    private bool _isFirstRender = false;
    private List<MachineResponse> _machines = [];
    private const int MAX_LATEST_AGGREGATED_MACHINE_DATAS = 15;
    private MachineResponse _selectedMachine = new();
    private MachineDataValueTypeToCheckResponse _selectedValueType;
    private LatestRaportForMachineTableComponent _tableComponent;

    private async Task<string> GetJWTToken()
    {
        return await JSRuntime.InvokeAsync<string>("localStorage.getItem", "JWTToken");
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if(!firstRender)
        {
            return;
        }

        _isFirstRender = true;
        try
        {
            await webAPIService.GetNewJWTToken();
            _hubConnection = new HubConnectionBuilder()
                .WithUrl($"{configuration.GetConnectionString("WebAPI")}/hubs/latestAggregatedMachineDatas",
                options => options.AccessTokenProvider = GetJWTToken)
                .Build();
            SetHubConnectionMethods();
            await _hubConnection.StartAsync();
            var response = await webAPIService.SendAsync(HttpMethod.Get, "/api/machines");
            response.EnsureSuccessStatusCode();
            _machines = await response.Content.ReadFromJsonAsync<List<MachineResponse>>();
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
        StateHasChanged();
    }

    private async Task OnFilterByMachineDataValueTypeSelected(MachineDataValueTypeToCheckResponse 
        machineDataValueType)
    {
        _selectedValueType = machineDataValueType;
        await _chartComponent.FilterChartValues(_selectedValueType);
    }

    private async Task OnMachineSelected(MachineResponse machine)
    {
        _selectedMachine = machine;
        try
        {
            var response = await webAPIService.SendAsync(HttpMethod.Get, $"/api/aggregatedMachineDatas/{
                _selectedMachine.MachineId}/{DateTime.UtcNow.AddMinutes(MAX_LATEST_AGGREGATED_MACHINE_DATAS
                * -2).ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
                AggregationDuration.twoMinutes}/{MAX_LATEST_AGGREGATED_MACHINE_DATAS}");
            response.EnsureSuccessStatusCode();
            _aggregatedMachineDatas = await response.Content.ReadFromJsonAsync
                <AggregatedMachineDatasForMachineResponse>();
            await _chartComponent.UpdateChartValues(_aggregatedMachineDatas, machine.MachineName);
            await _tableComponent.UpdateTableValues(_aggregatedMachineDatas, machine);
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

    private void SetHubConnectionMethods()
    {
        _hubConnection.On(nameof(ILatestAggregatedMachineDatasHubClient.OnNewLatestAggregatedMachineData), 
            async() =>
        {
            if(_aggregatedMachineDatas.MachineId == Guid.Empty)
            {
                return;
            }
            else if(_aggregatedMachineDatas.AggregatedMachineDatasForDateTimes.Count 
                == MAX_LATEST_AGGREGATED_MACHINE_DATAS)
            {
                _aggregatedMachineDatas.AggregatedMachineDatasForDateTimes.RemoveAt(0);
            }

            try
            {
                var response = await webAPIService.SendAsync(HttpMethod.Get, $"/api/aggregatedMachineDatas/{
                    _selectedMachine.MachineId}/{DateTime.UtcNow.AddMinutes(-2).ToString
                    (GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
                    AggregationDuration.twoMinutes}/1");
                response.EnsureSuccessStatusCode();
                var aggregatedMachineData = await response.Content.ReadFromJsonAsync
                    <AggregatedMachineDatasForMachineResponse>();
                _aggregatedMachineDatas.AggregatedMachineDatasForDateTimes.Add
                    (aggregatedMachineData.AggregatedMachineDatasForDateTimes.First());
                await _chartComponent.UpdateChartValues(_aggregatedMachineDatas, _selectedMachine.MachineName);
                if(_selectedValueType is not null)
                {
                    await _chartComponent.FilterChartValues(_selectedValueType);
                }
                await _tableComponent.UpdateTableValues(_aggregatedMachineDatas, _selectedMachine);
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
        });
    }
}