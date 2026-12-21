using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using System.Net;

namespace MachinesManagementSystem.WebApp.Client.Controls.Dialogs;

public partial class AddMachineDialogComponent(IWebAPIService webAPIService, 
    NavigationManager navigationManager, ISnackbar snackbar)
{
    private MachineAddRequest _machineAddRequest = new();
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; }

    private void Cancel()
    {
        MudDialog.Cancel();
    }

    private async Task OnValidSubmit(EditContext editContext)
    {
        try
        {
            var response = await webAPIService.SendAsync(HttpMethod.Post, "/api/machines", _machineAddRequest);
            response.EnsureSuccessStatusCode();
            MudDialog.Close();
        }
        catch(HttpRequestException e)
        {
            if (e.StatusCode is null)
            {
                snackbar.Add("Server is unavailable, try again later.", Severity.Warning);
            }
            else if (e.StatusCode == HttpStatusCode.Unauthorized)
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