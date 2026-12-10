namespace MachinesManagementSystem.MachinesManager.ServiceContracts;

public interface IMachinesManager
{
    Task ConnectToMachines();
    Task StartRunning(CancellationToken stoppingToken);
}