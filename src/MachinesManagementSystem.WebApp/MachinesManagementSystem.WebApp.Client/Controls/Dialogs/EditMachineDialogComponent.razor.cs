using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using System.Net;

namespace MachinesManagementSystem.WebApp.Client.Controls.Dialogs;

public partial class EditMachineDialogComponent(IWebAPIService webAPIService,
    NavigationManager navigationManager, ISnackbar snackbar)
{
    [Parameter]
    public MachineResponse MachineToUpdate { get; set; }
    private MachineUpdateRequest _machineUpdateRequest = new();

    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; }

    private void Cancel()
    {
        MudDialog.Cancel();
    }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        _machineUpdateRequest.IpAddress = MachineToUpdate.MachineIpAddress;
        _machineUpdateRequest.MachineId = MachineToUpdate.MachineId;
        _machineUpdateRequest.MachineName = MachineToUpdate.MachineName;
    }

    private async Task OnValidSubmit(EditContext editContext)
    {
        try
        {
            var response = await webAPIService.SendAsync(HttpMethod.Put, "/api/machines", _machineUpdateRequest);
            response.EnsureSuccessStatusCode();
            MudDialog.Close();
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
        MudDialog.Close(DialogResult.Cancel());
    }
}