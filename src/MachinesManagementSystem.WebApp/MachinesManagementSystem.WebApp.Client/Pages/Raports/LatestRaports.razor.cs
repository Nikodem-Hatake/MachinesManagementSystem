using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using MachinesManagementSystem.WebApp.Client.Controls.Raports;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System.Net;

namespace MachinesManagementSystem.WebApp.Client.Pages.Raports;

public partial class LatestRaports(IWebAPIService webAPIService, ISnackbar snackbar, 
    NavigationManager navigationManager)
{
    private LatestRaportForMachineChartComponent _chartComponent;
    private bool _isFirstRender = false;
    private List<MachineResponse> _machines = [];

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if(!firstRender)
        {
            return;
        }

        _isFirstRender = true;
        try
        {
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
        await _chartComponent.FilterChartValues(machineDataValueType);
    }

    private async Task OnMachineSelected(MachineResponse machine)
    {
        await _chartComponent.UpdateChartValues(machine);
    }
}