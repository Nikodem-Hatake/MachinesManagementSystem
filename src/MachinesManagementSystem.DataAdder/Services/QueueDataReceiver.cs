using MachinesManagementSystem.DataAdder.ServiceContracts;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Threading.Channels;

namespace MachinesManagementSystem.DataAdder.Services;

public class QueueDataReceiver : IQueueDataReceiver
{
    private IConnection _connection;
    public IChannel MachineChangesChannel { get; }
    private AsyncEventingBasicConsumer _machineChangesConsumer;
    public IChannel MachineDatasChannel { get; }
    private AsyncEventingBasicConsumer _machineDatasConsumer;

    public QueueDataReceiver(IConfiguration configuration)
    {
        var factory = new ConnectionFactory()
        {
            HostName = configuration["Broker:HostName"],
            Password = configuration["Broker:Password"],
            Port = int.Parse(configuration["Broker:Port"]),
            UserName = configuration["Broker:UserName"]
        };
        _connection = factory.CreateConnectionAsync().Result;

        MachineChangesChannel = _connection.CreateChannelAsync().Result;
        MachineChangesChannel.QueueDeclareAsync(configuration["Broker:MachineChangesQueueName"], 
            true, false, false).Wait();
        _machineChangesConsumer = new(MachineChangesChannel);

        MachineDatasChannel = _connection.CreateChannelAsync().Result;
        MachineDatasChannel.QueueDeclareAsync(configuration["Broker:MachineDatasQueueName"], 
            true, false, false).Wait();
        _machineDatasConsumer = new(MachineDatasChannel);
    }

    public void AddOnMachineChangesReceivedAsync(AsyncEventHandler<BasicDeliverEventArgs> onReceivedAsync)
    {
        _machineChangesConsumer.ReceivedAsync += onReceivedAsync;
    }

    public void AddOnMachineDatasReceivedAsync(AsyncEventHandler<BasicDeliverEventArgs> onReceivedAsync)
    {
        _machineDatasConsumer.ReceivedAsync += onReceivedAsync;
    }

    public async Task StartConnection()
    {
        await Task.Delay(15000);    //Waiting for WebAPI to be available.
        await MachineChangesChannel.BasicConsumeAsync(MachineChangesChannel.CurrentQueue, 
            false, _machineChangesConsumer);
        await MachineDatasChannel.BasicConsumeAsync(MachineDatasChannel.CurrentQueue, 
            false, _machineDatasConsumer);
    }
}