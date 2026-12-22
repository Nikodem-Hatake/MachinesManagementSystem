using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.MachinesManager.ServiceContracts;
using MachinesManagementSystem.Shared;
using MachinesManagementSystem.Shared.DTO.MachineDatas;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.Enums;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace MachinesManagementSystem.MachinesManager.Services;

public class FakeMachinesManager(IConfiguration configuration, IQueueDataReceiver queueDataReceiver,
    IQueueDataAdder queueDataAdder, ILogger<FakeMachinesManager> logger, ISqLiteDatabaseService 
    sqLiteDatabaseService) : IMachinesManager
{
    private JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
    private List<MachineForServiceResponse> _machines = [];

    private bool AddMachineValueTypeToCheck(MachineDataValueTypeToCheckForServiceResponse machineValueTypeToCheck)
    {
        var machine = _machines.FirstOrDefault(x => x.MachineId == machineValueTypeToCheck.MachineId);
        if(machine is null || machine.ValueTypesToCheck.Any(x => x.MachineDataValueTypeToCheckId 
            == machineValueTypeToCheck.MachineDataValueTypeToCheckId))
        {
            return false;
        }

        machine.ValueTypesToCheck.Add(machineValueTypeToCheck);
        return true;
    }

    public async Task ConnectToMachines()
    {
        await Task.Delay(15000);    //Waiting for WebAPI to be available.

        var client = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Get, configuration.GetConnectionString("WebAPI") 
            + "/api/machines/forService");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, configuration["APIKey"]);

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
        SendMachineConnectionUpdateToQueue(machine).Wait();
        return true;
    }

    private bool DeleteMachine(MachineDeleteRequest machineDeleteRequest)
    {
        var machineToDelete = _machines.FirstOrDefault(x => x.MachineId == machineDeleteRequest.MachineId);
        if(machineToDelete is null)
        {
            return false;
        }

        return _machines.Remove(machineToDelete);
    }

    private void DisconnectMachine(MachineForServiceResponse machine)
    {
        _machines.Remove(machine);
    }

    private MachineDataAddRequest GenerateRandomData(Guid machineId, 
        MachineDataValueTypeToCheckForServiceResponse valueType)
    {
        return new()
        {
            CollectedAtDate = DateTime.UtcNow,
            MachineId = machineId,
            Value = Random.Shared.NextDouble() + Random.Shared.Next
                ((int)valueType.MachineDataValueTypeToCheckMinValue, (int)valueType.MachineDataValueTypeToCheckMaxValue),
            MachineValueTypeToCheckId = valueType.MachineDataValueTypeToCheckId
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
                case MachineChangeType.addMachineValueTypeToCheck:
                {
                    return AddMachineValueTypeToCheck(JsonSerializer.Deserialize
                        <MachineDataValueTypeToCheckForServiceResponse>(machineChangesDTO.ObjectJSON,
                        _jsonSerializerOptions));
                }
                case MachineChangeType.connectNewMachine:
                {
                    return ConnectToNewMachine(JsonSerializer.Deserialize<MachineForServiceResponse>
                        (machineChangesDTO.ObjectJSON, _jsonSerializerOptions));
                }
                case MachineChangeType.deleteMachine:
                {
                    return DeleteMachine(JsonSerializer.Deserialize<MachineDeleteRequest>
                        (machineChangesDTO.ObjectJSON, _jsonSerializerOptions));
                }
                case MachineChangeType.removeMachineValueTypeToCheck:
                {
                    return RemoveMachineValueTypeToCheck(JsonSerializer.Deserialize
                        <MachineDataValueTypeToCheckRemoveRequest>(machineChangesDTO.ObjectJSON, 
                        _jsonSerializerOptions));
                }
                case MachineChangeType.updateMachine:
                {
                    return UpdateMachine(JsonSerializer.Deserialize<MachineUpdateRequest>
                        (machineChangesDTO.ObjectJSON, _jsonSerializerOptions));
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

    private bool RemoveMachineValueTypeToCheck(MachineDataValueTypeToCheckRemoveRequest request)
    {
        var machine = _machines.FirstOrDefault(x => x.ValueTypesToCheck.Any(x => x.MachineDataValueTypeToCheckId
            == request.MachineDataValueTypeToCheckId));
        if(machine is null)
        {
            return false;
        }

        var valueTypeToRemove = machine.ValueTypesToCheck.First(x => x.MachineDataValueTypeToCheckId
            == request.MachineDataValueTypeToCheckId);
        machine.ValueTypesToCheck.Remove(valueTypeToRemove);
        return true;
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
        }
        else
        {
            machine.IpAddress = machineUpdateRequest.IpAddress;
        }
        return true;
    }
}