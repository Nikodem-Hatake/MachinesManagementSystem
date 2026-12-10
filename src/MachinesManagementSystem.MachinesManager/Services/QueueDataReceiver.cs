using MachinesManagementSystem.MachinesManager.ServiceContracts;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace MachinesManagementSystem.MachinesManager.Services;

public class QueueDataReceiver : IQueueDataReceiver
{
    private IConnection _connection;
    public IChannel MachineChangesFromAPIChannel { get; }
    private AsyncEventingBasicConsumer _machineChangesFromAPIConsumer;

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

        MachineChangesFromAPIChannel = _connection.CreateChannelAsync().Result;
        MachineChangesFromAPIChannel.QueueDeclareAsync(configuration["Broker:MachineChangesFromAPIQueueName"], 
            true, false, false).Wait();
        _machineChangesFromAPIConsumer = new(MachineChangesFromAPIChannel);
    }

    public void AddOnMachineChangesFromAPIReceivedAsync(AsyncEventHandler<BasicDeliverEventArgs> onReceivedAsync)
    {
        _machineChangesFromAPIConsumer.ReceivedAsync += onReceivedAsync;
    }

    public async Task StartConnection()
    {
        await MachineChangesFromAPIChannel.BasicConsumeAsync(MachineChangesFromAPIChannel.CurrentQueue, 
            false, _machineChangesFromAPIConsumer);
    }
}