using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace MachinesManagementSystem.MachinesManager.ServiceContracts;

public interface IQueueDataReceiver
{
    void AddOnMachineChangesFromAPIReceivedAsync(AsyncEventHandler<BasicDeliverEventArgs> onReceivedAsync);
    IChannel MachineChangesFromAPIChannel { get; }
    Task StartConnection();
}