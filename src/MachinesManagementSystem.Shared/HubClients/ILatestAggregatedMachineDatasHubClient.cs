namespace MachinesManagementSystem.Shared.HubClients;

public interface ILatestAggregatedMachineDatasHubClient
{
    Task OnNewLatestAggregatedMachineData();
}