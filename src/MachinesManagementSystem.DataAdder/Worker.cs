using MachinesManagementSystem.DataAdder.ServiceContracts;

namespace MachinesManagementSystem.DataAdder;

public class Worker(ILogger<Worker> logger, IDataAdderToAPI dataAdder, 
    IQueueDataReceiver queueDataReceiver, ISqLiteDatabaseService sqLiteDatabaseService) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        sqLiteDatabaseService.EnsureDatabaseCreated();
        dataAdder.MachineChangesChannel = queueDataReceiver.MachineChangesChannel;
        dataAdder.MachineDatasChannel = queueDataReceiver.MachineDatasChannel;
        queueDataReceiver.AddOnMachineChangesReceivedAsync(dataAdder.AddMachineChanges);
        queueDataReceiver.AddOnMachineDatasReceivedAsync(dataAdder.AddMachineData);
        await queueDataReceiver.StartConnection();
        await sqLiteDatabaseService.SendUnsendedRequests();

        while(!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Worker running at: {time}", DateTime.UtcNow);
            await Task.Delay(1000, stoppingToken);
        }
    }
}