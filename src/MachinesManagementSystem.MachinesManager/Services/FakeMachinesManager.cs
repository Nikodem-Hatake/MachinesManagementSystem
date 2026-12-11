using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.MachinesManager.ServiceContracts;
using MachinesManagementSystem.Shared;
using MachinesManagementSystem.Shared.DTO.MachineDatas;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace MachinesManagementSystem.MachinesManager.Services;

public class FakeMachinesManager(IConfiguration configuration, IQueueDataReceiver queueDataReceiver,
    IQueueDataAdder queueDataAdder, ILogger<FakeMachinesManager> logger, ISqLiteDatabaseService 
    sqLiteDatabaseService) : IMachinesManager
{
    private List<MachineForServiceResponse> _machines = [];

    public async Task ConnectToMachines()
    {
        await Task.Delay(15000);    //Waiting for WebAPI to be available.

        var client = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Get, configuration.GetConnectionString("WebAPI") 
            + "/api/machines/forService");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, configuration.GetConnectionString("APIKey"));

        var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        _machines = await response.Content.ReadFromJsonAsync<List<MachineForServiceResponse>>();
        foreach(var machine in _machines)
        {
            await SendMachineConnectionUpdateToQueue(machine);
        }
    }

    private bool ConnectToNewMachine(MachineForServiceResponse machine)
    {
        if(_machines.Any(x => x.MachineId == machine.MachineId))
        {
            return false;
        }

        _machines.Add(machine);
        return true;
    }

    private void DisconnectMachine(MachineForServiceResponse machine)
    {
        _machines.Remove(machine);
    }

    private MachineDataAddRequest GenerateRandomData(Guid machineId, MachineDataValueType valueType)
    {
        return new()
        {
            CollectedAtDate = DateTime.UtcNow,
            MachineId = machineId,
            Value = valueType switch
            {
                MachineDataValueType.temperature => Random.Shared.NextDouble() * 90.0 + 30.0,
                MachineDataValueType.motorsSpeed => Random.Shared.NextDouble() * 15.0 + 10.0,
                MachineDataValueType.processedResourcesSinceChecking => Random.Shared.Next(3),
            },
            ValueType = valueType
        };
    }

    private List<MachineDataAddRequest> GetMachineDatas(MachineForServiceResponse machine)
    {
        if(machine is null)
        {
            return [];
        }
        List<MachineDataAddRequest> machineDatas = [];
        foreach(var valueType in machine.ValueTypesToCheck)
        {
            machineDatas.Add(GenerateRandomData(machine.MachineId, valueType));
        }
        return machineDatas;
    }

    private bool HandleMachineChanges(MachineChangesDTO machineChangesDTO)
    {
        lock(_machines)
        {
            switch(machineChangesDTO.MachineChangeType)
            {
                case MachineChangeType.connectNewMachine:
                {
                    return ConnectToNewMachine(JsonSerializer.Deserialize<MachineForServiceResponse>
                        (machineChangesDTO.ObjectJSON, new JsonSerializerOptions()
                        {
                            PropertyNameCaseInsensitive = true
                        }));
                }
                case MachineChangeType.updateMachine:
                {
                    return UpdateMachine(JsonSerializer.Deserialize<MachineUpdateRequest>
                        (machineChangesDTO.ObjectJSON, new JsonSerializerOptions()
                        {
                            PropertyNameCaseInsensitive = true
                        }));
                }
            }
        }

        return false;
    }

    private async Task OnMachineChangesReceived(object obj, BasicDeliverEventArgs eventArgs)
    {
        logger.LogInformation("Machine changes received from queue at: {receivedDate}", DateTime.UtcNow);
        var message = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
        
        try
        {
            var machineChanges = JsonSerializer.Deserialize<MachineChangesDTO>(message,
                new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                });

            if(!HandleMachineChanges(machineChanges))
            {
                await queueDataReceiver.MachineChangesFromAPIChannel
                    .BasicAckAsync(eventArgs.DeliveryTag, false);
            }
            else
            {
                await queueDataReceiver.MachineChangesFromAPIChannel
                    .BasicNackAsync(eventArgs.DeliveryTag, false, false);
            }
        }
        catch(Exception e)
        {
            logger.LogError("Exception was thrown when converting received data from queue to {valueType} : {exception}",
                nameof(MachineUpdateRequest), e.Message);
            return;
        }
    }

    private async Task SendMachineConnectionUpdateToQueue(MachineForServiceResponse machine)
    {
        try
        {
            logger.LogInformation("Sending machine connection update to queue at {datetime}", DateTime.UtcNow);
            await queueDataAdder.SendDataToMachineChangesQueue(JsonSerializer.Serialize
                (new MachineConnectionUpdateRequest()
            {
                ConnectionStatus = ConnectionStatus.connected,
                MachineId = machine.MachineId
            }));
        }
        catch (Exception e)
        {
            logger.LogError("Exception was thrown when adding machine changes to queue: {exception}",
                e.Message);
        }
    }

    private async Task SendMachineDatasToQueue(List<MachineDataAddRequest> machineDatas)
    {
        if(machineDatas.Count == 0)
        {
            return;
        }

        foreach(var machineData in machineDatas)
        {
            await SendSingleMachineDataToQueue(machineData);
        }
    }

    private async Task SendSingleMachineDataToQueue(MachineDataAddRequest machineData)
    {
        string machineDataJSON = JsonSerializer.Serialize(machineData);
        try
        {
            logger.LogInformation("Sending machine data to queue at {datetime}", DateTime.UtcNow);
            await queueDataAdder.SendDataToMachineDatasQueue(machineDataJSON);
        }
        catch(Exception e)
        {
            logger.LogError("Exception was thrown when adding machine datas to queue: {exception}",
                e.Message);
            await sqLiteDatabaseService.AddMachineData(machineDataJSON);
        }
    }

    public async Task StartRunning(CancellationToken stoppingToken)
    {
        sqLiteDatabaseService.EnsureDatabaseCreated();
        await sqLiteDatabaseService.SendUnsendedMachineDataToQueue(queueDataAdder);
        queueDataReceiver.AddOnMachineChangesFromAPIReceivedAsync(OnMachineChangesReceived);
        await queueDataReceiver.StartConnection();

        while(!stoppingToken.IsCancellationRequested)
        {
            lock(_machines)
            {
                foreach(var machine in _machines)
                {
                    var machineDatas = GetMachineDatas(machine);
                    Task.Delay(250, stoppingToken).Wait();  //Simulating the waiting for another data.
                    SendMachineDatasToQueue(machineDatas).Wait();
                }
            }
        }
    }

    private bool UpdateMachine(MachineUpdateRequest machineUpdateRequest)
    {
        var machine = _machines.FirstOrDefault(x => x.MachineId == machineUpdateRequest.MachineId);
        if(machine is null)
        {
            return false;
        }

        if(machineUpdateRequest.IpAddress is null)
        {
            DisconnectMachine(machine);
            return true;
        }

        if(machineUpdateRequest.IsDataValueTypeNeedsToBeRemovedFromChecking)
        {
            machine.ValueTypesToCheck.Remove(machineUpdateRequest.DataValueType.Value);
        }
        else if(machineUpdateRequest.DataValueType is not null)
        {
            if (machine.ValueTypesToCheck.Any(x => x == machineUpdateRequest.DataValueType.Value))
            {
                return false;
            }

            machine.ValueTypesToCheck.Add(machineUpdateRequest.DataValueType.Value);
        }

        return true;
    }
}