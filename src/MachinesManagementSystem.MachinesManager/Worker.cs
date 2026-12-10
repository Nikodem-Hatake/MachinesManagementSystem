using MachinesManagementSystem.MachinesManager.ServiceContracts;

namespace MachinesManagementSystem.MachinesManager;

public class Worker(IMachinesManager machinesManager) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await machinesManager.ConnectToMachines();
        await machinesManager.StartRunning(stoppingToken);
    }
}