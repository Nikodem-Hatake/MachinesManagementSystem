using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.HubClients;
using MachinesManagementSystem.WebApp.Client.Controls.Dialogs;
using MachinesManagementSystem.WebApp.Client.Controls.Machine;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;
using MudBlazor;
using System.Net;

namespace MachinesManagementSystem.WebApp.Client.Pages.Machine;

public partial class ManageMachinesDataValueTypesToCheck(IWebAPIService webAPIService,
    ISnackbar snackbar, NavigationManager navigationManager, IConfiguration configuration,
    IJSRuntime JSRuntime, IDialogService dialogService)
{
    private bool _isFirstRender = false;
    private MachineDataValueTypesToCheckManageTableComponent _machineDataValueTypesToCheckManageTableComponent;
    private List<MachineResponse> _machines = [];
    private MachineSelectComponent _machineSelectComponent;
    private HubConnection _machinesManagementHubConnection;
    private MachineResponse _selectedMachine = new()
    {
        MachineId = Guid.Empty
    };
    private SemaphoreSlim _semaphore = new(1, 1);

    private async Task<string?> GetJWTToken()
    {
        return await JSRuntime.InvokeAsync<string>("localStorage.getItem", "JWTToken");
    }

    private async Task OnAddDataValueTypeButtonClicked()
    {
        await _semaphore.WaitAsync();

        var dialog = await dialogService.ShowAsync<AddMachineDataValueTypeToCheckDialogComponent>(
            new DialogParameters<AddMachineDataValueTypeToCheckDialogComponent>()
            {
                { x => x.Machine, _selectedMachine }
            });
        var result = await dialog.Result;
        if(!result.Canceled)
        {
            snackbar.Add("Successfully added data value type", Severity.Success);
        }

        _semaphore.Release();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if(!firstRender)
        {
            return;
        }

        _isFirstRender = true;
        await _semaphore.WaitAsync();

        try
        {
            await webAPIService.GetNewJWTToken();
            _machinesManagementHubConnection = new HubConnectionBuilder()
                .WithUrl($"{configuration.GetConnectionString("WebAPI")}/hubs/machinesManagement",
                options => options.AccessTokenProvider = GetJWTToken)
                .WithAutomaticReconnect()
                .Build();
            SetHubConnectionMethods();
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

    private async Task OnDeleteDataValueTypeButtonClicked(MachineDataValueTypeToCheckResponse dataValueType)
    {
        await _semaphore.WaitAsync();

        var dialog = await dialogService.ShowAsync<DeleteMachineDataValueTypeToCheckDialogComponent>(
            new DialogParameters<DeleteMachineDataValueTypeToCheckDialogComponent>()
            {
                { x => x.DataValueTypeToDelete, dataValueType }
            });
        var result = await dialog.Result;
        if(!result.Canceled)
        {
            snackbar.Add("Successfully deleted data value type", Severity.Success);
        }

        _semaphore.Release();
    }

    private async Task OnMachineValueChanged(MachineResponse machine)
    {
        await _semaphore.WaitAsync();

        _selectedMachine = machine;
        await _machineDataValueTypesToCheckManageTableComponent.SetSelectedMachine(_selectedMachine);

        _semaphore.Release();
    }

    private void SetHubConnectionMethods()
    {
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

                _semaphore.Release();
            });

        _machinesManagementHubConnection.On<MachineDeleteRequest>(nameof(IMachinesManagementHubClient
            .OnMachineDeleted), async (machineDeleteRequest) =>
            {
                await _semaphore.WaitAsync();

                if(_selectedMachine.MachineId == machineDeleteRequest.MachineId)
                {
                    await _machineDataValueTypesToCheckManageTableComponent.SetSelectedMachine(null);
                    await _machineSelectComponent.SetMachine(null);
                }
                _machines.RemoveAll(x => x.MachineId == machineDeleteRequest.MachineId);
                await InvokeAsync(StateHasChanged);

                _semaphore.Release();
            });

        _machinesManagementHubConnection.On<MachineDataValueTypeToCheckResponse>(nameof(IMachinesManagementHubClient
            .OnMachineDataValueTypeToCheckAdded), async (machineDataValueType) =>
            {
                await _semaphore.WaitAsync();

                var machineToAddDataValueTypeTo = _machines.FirstOrDefault(x => x.MachineId ==
                    machineDataValueType.MachineDataValueTypeToCheckMachineId);
                if(machineToAddDataValueTypeTo is not null)
                {
                    machineToAddDataValueTypeTo.MachineValueTypesToCheck.Add(machineDataValueType);
                    if(machineToAddDataValueTypeTo.MachineId == _selectedMachine.MachineId)
                    {
                        await _machineDataValueTypesToCheckManageTableComponent
                            .SetSelectedMachine(_selectedMachine);
                    }
                }

                _semaphore.Release();
            });

        _machinesManagementHubConnection.On<MachineDataValueTypeToCheckRemoveRequest>(nameof(
            IMachinesManagementHubClient.OnMachineDataValueTypeToCheckDeleted), async (removeRequest) =>
            {
                await _semaphore.WaitAsync();

                var machineThatHasDataValueTypeRemoved = _machines.FirstOrDefault(x => x.MachineValueTypesToCheck
                    .Any(x => x.MachineDataValueTypeToCheckId == removeRequest.MachineDataValueTypeToCheckId));
                if(machineThatHasDataValueTypeRemoved is not null)
                {
                    machineThatHasDataValueTypeRemoved.MachineValueTypesToCheck.RemoveAll(x =>
                        x.MachineDataValueTypeToCheckId == removeRequest.MachineDataValueTypeToCheckId);
                    if(machineThatHasDataValueTypeRemoved.MachineId == _selectedMachine.MachineId)
                    {
                        await _machineDataValueTypesToCheckManageTableComponent
                            .SetSelectedMachine(_selectedMachine);
                    }
                }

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
                else if(_selectedMachine.MachineId == machine.MachineId)
                {
                    _selectedMachine = machine;
                    await _machineSelectComponent.SetMachineName(_selectedMachine);
                }
                else
                {
                    _machines[_machines.IndexOf(machineToUpdate)] = machine;
                    await _machineSelectComponent.SetMachineName(_selectedMachine);
                }

                _semaphore.Release();
            });
    }
}