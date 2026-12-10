using MachinesManagementSystem.MachinesManager.ServiceContracts;
using RabbitMQ.Client;
using System.Text;

namespace MachinesManagementSystem.MachinesManager.Services;

public class QueueDataAdder : IQueueDataAdder
{
    private IConnection _connection;
    private IChannel _machineChangesQueueChannel;
    private IChannel _machineDatasQueueChannel;

    public QueueDataAdder(IConfiguration configuration)
    {
        var factory = new ConnectionFactory()
        {
            HostName = configuration["Broker:HostName"],
            Password = configuration["Broker:Password"],
            Port = int.Parse(configuration["Broker:Port"]),
            UserName = configuration["Broker:UserName"]
        };
        _connection = factory.CreateConnectionAsync().Result;

        _machineChangesQueueChannel = _connection.CreateChannelAsync().Result;
        _machineChangesQueueChannel.QueueDeclareAsync(configuration["Broker:MachineChangesQueueName"],
            true, false, false).Wait();
        _machineDatasQueueChannel = _connection.CreateChannelAsync().Result;
        _machineDatasQueueChannel.QueueDeclareAsync(configuration["Broker:MachineDatasQueueName"],
            true, false, false).Wait();
    }

    public async Task SendDataToMachineChangesQueue(string message)
    {
        await _machineChangesQueueChannel.BasicPublishAsync("", _machineChangesQueueChannel.CurrentQueue, 
            Encoding.UTF8.GetBytes(message));
    }

    public async Task SendDataToMachineDatasQueue(string message)
    {
        await _machineDatasQueueChannel.BasicPublishAsync("", _machineDatasQueueChannel.CurrentQueue,
            Encoding.UTF8.GetBytes(message));
    }
}