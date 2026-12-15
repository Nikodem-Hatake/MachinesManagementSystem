namespace MachinesManagementSystem.AggregationRequestSender.ServiceContracts;

public interface IRequestSender
{
    Task StartSendingRequests(CancellationToken cancellationToken);
}