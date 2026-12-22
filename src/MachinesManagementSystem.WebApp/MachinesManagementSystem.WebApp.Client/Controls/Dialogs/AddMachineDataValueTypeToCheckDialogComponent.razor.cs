using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using System.Net;

namespace MachinesManagementSystem.WebApp.Client.Controls.Dialogs;

public partial class AddMachineDataValueTypeToCheckDialogComponent(IWebAPIService webAPIService,
    ISnackbar snackbar, NavigationManager navigationManager)
{
    private MachineDataValueTypeToCheckAddRequest _machineDataValueTypeToCheckAddRequest = new();
    [Parameter]
    public MachineResponse Machine { get; set; }
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; }

    private void Cancel()
    {
        MudDialog.Cancel();
    }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        _machineDataValueTypeToCheckAddRequest.MachineId = Machine.MachineId;
    }

    private async Task OnValidSubmit(EditContext editContext)
    {
        if(_machineDataValueTypeToCheckAddRequest.MinValue > _machineDataValueTypeToCheckAddRequest.MaxValue)
        {
            snackbar.Add("Min value must be smaller than max value", Severity.Warning);
            return;
        }

        try
        {
            var response = await webAPIService.SendAsync(HttpMethod.Post, "/api/machineDataValueTypesToCheck", 
                _machineDataValueTypeToCheckAddRequest);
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