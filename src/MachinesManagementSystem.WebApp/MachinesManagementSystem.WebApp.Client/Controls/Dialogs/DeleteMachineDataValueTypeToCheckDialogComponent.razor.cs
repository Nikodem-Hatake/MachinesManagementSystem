using ApexCharts;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.WebApp.Client.ServiceContracts;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System.Net;

namespace MachinesManagementSystem.WebApp.Client.Controls.Dialogs;

public partial class DeleteMachineDataValueTypeToCheckDialogComponent(IWebAPIService webAPIService,
    ISnackbar snackbar, NavigationManager navigationManager)
{
    [Parameter]
    public MachineDataValueTypeToCheckResponse DataValueTypeToDelete { get; set; }
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; }

    private void Cancel()
    {
        MudDialog.Cancel();
    }

    private async Task OnDeleteButtonClicked()
    {
        try
        {
            var response = await webAPIService.SendAsync(HttpMethod.Delete, "/api/machineDataValueTypesToCheck", 
                new MachineDataValueTypeToCheckRemoveRequest() 
                { 
                    MachineDataValueTypeToCheckId = DataValueTypeToDelete.MachineDataValueTypeToCheckId
                });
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