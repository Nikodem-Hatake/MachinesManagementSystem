using MachinesManagementSystem.Shared;
using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using MachinesManagementSystem.Shared.HubClients;
using MachinesManagementSystem.WebApp.Client.Controls.Machine;
using MachinesManagementSystem.WebApp.Client.Controls.Raports;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;
using MudBlazor;
using System.Net;

namespace MachinesManagementSystem.WebApp.Client.Pages.Raports;

public partial class LatestRaports(IWebAPIService webAPIService, ISnackbar snackbar, 
    IConfiguration configuration, IJSRuntime JSRuntime, NavigationManager navigationManager)
{
    private AggregatedMachineDatasForMachineResponse _aggregatedMachineDatas = new()
    {
        AggregatedMachineDatasForDateTimes = [],
        MachineId = Guid.Empty
    };
    private RaportForMachineChartComponent _chartComponent;
    private ChartFilterMachineDataValueTypeSelectComponent _filterChartBySelectComponent;
    private bool _isFirstRender = false;
    private HubConnection _latestAggregatedMachineDatasHubConnection;
    private MachineSelectComponent _machineSelectComponent;
    private List<MachineResponse> _machines = [];
    private HubConnection _machinesManagementHubConnection;
    private MachineToGetRaportForComponent _machineToGetRaportForComponent;
    private MachineResponse _selectedMachine = new();
    private MachineDataValueTypeToCheckResponse _selectedValueType;
    private SemaphoreSlim _semaphore = new(1, 1);
    private RaportForMachineTableComponent _tableComponent;

    private async Task<string?> GetJWTToken()
    {
        return await JSRuntime.InvokeAsync<string>("localStorage.getItem", "JWTToken");
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if(!firstRender)
        {
            return;
        }

        await _semaphore.WaitAsync();
        _isFirstRender = true;

        try
        {
            await webAPIService.GetNewJWTToken();
            _latestAggregatedMachineDatasHubConnection = new HubConnectionBuilder()
                .WithUrl($"{configuration.GetConnectionString("WebAPI")}/hubs/latestAggregatedMachineDatas",
                options => options.AccessTokenProvider = GetJWTToken)
                .WithAutomaticReconnect()
                .Build();
            _machinesManagementHubConnection = new HubConnectionBuilder()
                .WithUrl($"{configuration.GetConnectionString("WebAPI")}/hubs/machinesManagement",
                options => options.AccessTokenProvider = GetJWTToken)
                .WithAutomaticReconnect()
                .Build();
            SetHubConnectionMethods();
            await _latestAggregatedMachineDatasHubConnection.StartAsync();
            await _machinesManagementHubConnection.StartAsync();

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
                _semaphore.Release();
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

        _semaphore.Release();
        StateHasChanged();
    }

    private async Task OnFilterByMachineDataValueTypeSelected(MachineDataValueTypeToCheckResponse 
        machineDataValueType)
    {
        await _semaphore.WaitAsync();

        _selectedValueType = machineDataValueType;
        await _chartComponent.FilterChartValues(_selectedValueType);

        _semaphore.Release();
    }

    private async Task OnMachineSelected(MachineResponse machine)
    {
        _selectedMachine = machine;
        try
        {
            var response = await webAPIService.SendAsync(HttpMethod.Get, $"/api/aggregatedMachineDatas/{_selectedMachine.MachineId}/{DateTime.UtcNow.AddMinutes(GlobalConstants
                .MAX_NUMBER_OF_AGGREGATED_DATA_TO_GET_FROM_SINGLE_REQUEST
                * -2).ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{AggregationDuration.twoMinutes}/{GlobalConstants
                .MAX_NUMBER_OF_AGGREGATED_DATA_TO_GET_FROM_SINGLE_REQUEST}");
            response.EnsureSuccessStatusCode();
            _aggregatedMachineDatas = await response.Content.ReadFromJsonAsync
                <AggregatedMachineDatasForMachineResponse>();
            _aggregatedMachineDatas.AggregatedMachineDatasForDateTimes.RemoveAll
                (x => x.AggregatedMachineDatas.Count == 0);

            await _machineToGetRaportForComponent.SetMachine(machine);
            await _chartComponent.UpdateChartValues(_aggregatedMachineDatas, machine.MachineName);
            await _tableComponent.UpdateTableValues(_aggregatedMachineDatas, machine);
            await _filterChartBySelectComponent.SetSelectedMachine(machine);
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
    private async Task OnMachineSelectedEvent(MachineResponse machine)
    {
        await _semaphore.WaitAsync();

        await OnMachineSelected(machine);

        _semaphore.Release();
    }

    private void SetHubConnectionMethods()
    {
        _latestAggregatedMachineDatasHubConnection.On(nameof(ILatestAggregatedMachineDatasHubClient
            .OnNewLatestAggregatedMachineData), async() =>
        {
            await _semaphore.WaitAsync();

            if(_aggregatedMachineDatas.MachineId == Guid.Empty)
            {
                _semaphore.Release();
                return;
            }
            else if(_aggregatedMachineDatas.AggregatedMachineDatasForDateTimes.Count 
                == GlobalConstants.MAX_NUMBER_OF_AGGREGATED_DATA_TO_GET_FROM_SINGLE_REQUEST)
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

                if(aggregatedMachineData.AggregatedMachineDatasForDateTimes.Count > 0)
                {
                    _aggregatedMachineDatas.AggregatedMachineDatasForDateTimes.Add
                        (aggregatedMachineData.AggregatedMachineDatasForDateTimes.First());
                    await _chartComponent.UpdateChartValues(_aggregatedMachineDatas, _selectedMachine.MachineName);
                    if (_selectedValueType is not null)
                    {
                        await _chartComponent.FilterChartValues(_selectedValueType);
                    }
                    await _tableComponent.UpdateTableValues(_aggregatedMachineDatas, _selectedMachine);
                }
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

            _semaphore.Release();
        });

        _machinesManagementHubConnection.On<MachineResponse>(nameof(IMachinesManagementHubClient.OnMachineAdded),
            async(machine) =>
            {
                await _semaphore.WaitAsync();

                _machines.Add(machine);
                await InvokeAsync(StateHasChanged);

                _semaphore.Release();
            });

        _machinesManagementHubConnection.On<MachineConnectionUpdateRequest>(nameof(IMachinesManagementHubClient
            .OnMachineConnectionUpdated), async(machineConnectionUpdateRequest) =>
            {
                await _semaphore.WaitAsync();

                var machine = _machines.FirstOrDefault(x => x.MachineId
                    == machineConnectionUpdateRequest.MachineId);
                if(machine is null)
                {
                    _semaphore.Release();
                    return;
                }
                machine.MachineConnectionStatus = machineConnectionUpdateRequest.ConnectionStatus;
                snackbar.Add($"Machine {machine.MachineName} has connection status of: " +
                    $"{machineConnectionUpdateRequest.ConnectionStatus}");
                if(machine.MachineId == _selectedMachine.MachineId)
                {
                    await _machineToGetRaportForComponent.SetMachine(machine);
                }

                _semaphore.Release();
            });

        _machinesManagementHubConnection.On<MachineDataValueTypeToCheckResponse>(nameof(IMachinesManagementHubClient
            .OnMachineDataValueTypeToCheckAdded), async(machineDataValueType) =>
            {
                await _semaphore.WaitAsync();

                if(machineDataValueType.MachineDataValueTypeToCheckMachineId == _selectedMachine.MachineId)
                {
                    _selectedMachine.MachineValueTypesToCheck.Add(machineDataValueType);
                    await _filterChartBySelectComponent.AddMachineDataValueType(_selectedMachine);
                }

                _semaphore.Release();
            });

        _machinesManagementHubConnection.On<MachineDataValueTypeToCheckRemoveRequest>(nameof(
            IMachinesManagementHubClient.OnMachineDataValueTypeToCheckDeleted), async (removeRequest) =>
            {
                await _semaphore.WaitAsync();

                if(_selectedValueType.MachineDataValueTypeToCheckId == removeRequest.MachineDataValueTypeToCheckId)
                {
                    _selectedMachine.MachineValueTypesToCheck.RemoveAll(x => x.MachineDataValueTypeToCheckId
                        ==  removeRequest.MachineDataValueTypeToCheckId);
                    await _filterChartBySelectComponent.SetSelectedMachine(_selectedMachine);
                    await _chartComponent.UpdateChartValues(new() { AggregatedMachineDatasForDateTimes = [] },
                        _selectedMachine.MachineName);
                }
                else if(_selectedMachine.MachineValueTypesToCheck.Any(x => x.MachineDataValueTypeToCheckId
                    == removeRequest.MachineDataValueTypeToCheckId))
                {
                    _selectedMachine.MachineValueTypesToCheck.RemoveAll(x => x.MachineDataValueTypeToCheckId
                        == removeRequest.MachineDataValueTypeToCheckId);
                    await _filterChartBySelectComponent.SetSelectedMachine(_selectedMachine);
                }
                else
                {
                    var machineThatHasDataValueTypeRemoved = _machines.FirstOrDefault(x => x.MachineValueTypesToCheck
                        .Any(x => x.MachineDataValueTypeToCheckId == removeRequest.MachineDataValueTypeToCheckId));
                    if(machineThatHasDataValueTypeRemoved is not null)
                    {
                        machineThatHasDataValueTypeRemoved.MachineValueTypesToCheck.RemoveAll(x =>
                            x.MachineDataValueTypeToCheckId == removeRequest.MachineDataValueTypeToCheckId);
                    }
                }

                _semaphore.Release();
            });

        _machinesManagementHubConnection.On<MachineDeleteRequest>(nameof(IMachinesManagementHubClient
            .OnMachineDeleted), async(machineDeleteRequest) =>
            {
                await _semaphore.WaitAsync();

                if(_selectedMachine.MachineId ==  machineDeleteRequest.MachineId)
                {
                    _selectedMachine = new()
                    {
                        MachineValueTypesToCheck = []
                    };
                    await _filterChartBySelectComponent.SetSelectedMachine(_selectedMachine);
                    await _machineSelectComponent.SetMachine(null);
                    await _machineToGetRaportForComponent.SetMachine(null);
                    await _chartComponent.UpdateChartValues(new() { AggregatedMachineDatasForDateTimes = [] },
                        string.Empty);
                    await _tableComponent.UpdateTableValues(new() { AggregatedMachineDatasForDateTimes = [] },
                        _selectedMachine);
                }
                _machines.RemoveAll(x => x.MachineId == machineDeleteRequest.MachineId);
                await InvokeAsync(StateHasChanged);

                _semaphore.Release();
            });

        _machinesManagementHubConnection.On<MachineResponse>(nameof(IMachinesManagementHubClient.OnMachineUpdated),
            async(machine) =>
            {
                await _semaphore.WaitAsync();

                var machineToUpdate = _machines.FirstOrDefault(x => x.MachineId == machine.MachineId);
                if(machineToUpdate is null)
                {
                    _semaphore.Release();
                    return;
                }
                else if(_selectedMachine.MachineId == machineToUpdate.MachineId)
                {
                    _selectedMachine = machine;
                    await _chartComponent.UpdateChartTitle(_selectedMachine.MachineName);
                    await _machineSelectComponent.SetMachineName(_selectedMachine);
                    await _machineToGetRaportForComponent.SetMachine(_selectedMachine);
                    await _tableComponent.UpdateTableTitle(_selectedMachine);
                }
                else
                {
                    _machines[_machines.IndexOf(machineToUpdate)] = machine;
                    await _machineSelectComponent.SetMachineName(machine);
                }

                _semaphore.Release();
            });
    }
}