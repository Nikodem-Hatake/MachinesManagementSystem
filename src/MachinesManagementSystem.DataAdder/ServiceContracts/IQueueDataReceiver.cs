using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace MachinesManagementSystem.DataAdder.ServiceContracts;

public interface IQueueDataReceiver
{
    void AddOnMachineChangesReceivedAsync(AsyncEventHandler<BasicDeliverEventArgs> onReceivedAsync);
    void AddOnMachineDatasReceivedAsync(AsyncEventHandler<BasicDeliverEventArgs> onReceivedAsync);
    IChannel MachineChangesChannel { get; }
    IChannel MachineDatasChannel { get; }
    Task StartConnection();
}