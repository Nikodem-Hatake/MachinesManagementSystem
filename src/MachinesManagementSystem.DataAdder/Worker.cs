using MachinesManagementSystem.DataAdder.ServiceContracts;

namespace MachinesManagementSystem.DataAdder;

public class Worker(ILogger<Worker> logger, IDataAdderToAPI dataAdder, 
    IQueueDataReceiver queueDataReceiver) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        dataAdder.MachineChangesChannel = queueDataReceiver.MachineChangesChannel;
        dataAdder.MachineDatasChannel = queueDataReceiver.MachineDatasChannel;
        queueDataReceiver.AddOnMachineChangesReceivedAsync(dataAdder.AddMachineChanges);
        queueDataReceiver.AddOnMachineDatasReceivedAsync(dataAdder.AddMachineData);
        await queueDataReceiver.StartConnection();

        while(!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Worker running at: {time}", DateTime.UtcNow);
            await Task.Delay(1000, stoppingToken);
        }
    }
}