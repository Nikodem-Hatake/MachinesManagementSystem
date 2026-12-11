using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Shared.DTO.Machines;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace MachinesManagementSystem.Core.Services;

public class QueueMachineChangesSender(IConnectionFactory connectionFactory, 
    IConfiguration configuration) : IQueueMachineChangesSender
{
    public async Task SendMachineChanges(MachineChangesDTO machineChangesDTO)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();
        await channel.QueueDeclareAsync(configuration["Broker:MachineChangesFromAPIQueueName"], true, false, false);
        await channel.BasicPublishAsync("", channel.CurrentQueue, Encoding.UTF8.GetBytes
            (JsonSerializer.Serialize(machineChangesDTO)));
    }
}