using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Shared.DTO.Machines;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace MachinesManagementSystem.Core.Services;

public class QueueMachineChangesSender(IConnectionFactory connectionFactory, IConfiguration configuration, 
    ILogger<QueueMachineChangesSender> logger) : IQueueMachineChangesSender
{
    public async Task SendMachineChanges(MachineChangesDTO machineChangesDTO)
    {
        logger.LogInformation("Sending machine changes of type {machineChangesType}",
            machineChangesDTO.MachineChangeType);
        using var connection = await connectionFactory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();
        await channel.QueueDeclareAsync(configuration["Broker:MachineChangesFromAPIQueueName"], true, false, false);
        await channel.BasicPublishAsync("", channel.CurrentQueue, Encoding.UTF8.GetBytes
            (JsonSerializer.Serialize(machineChangesDTO)));
        logger.LogInformation("Sended machine changes of type {machineChangesType}",
            machineChangesDTO.MachineChangeType);
    }
}