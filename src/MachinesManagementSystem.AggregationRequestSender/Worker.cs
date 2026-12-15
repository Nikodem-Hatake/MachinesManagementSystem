using MachinesManagementSystem.AggregationRequestSender.ServiceContracts;

namespace MachinesManagementSystem.AggregationRequestSender;

public class Worker(IRequestSender requestSender) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(15000);    //Waiting for Web API to be available.
        await requestSender.StartSendingRequests(stoppingToken);
    }
}
