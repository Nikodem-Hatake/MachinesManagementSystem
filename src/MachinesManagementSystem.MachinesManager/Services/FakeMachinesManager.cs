using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.MachinesManager.ServiceContracts;
using MachinesManagementSystem.Shared;
using MachinesManagementSystem.Shared.DTO.MachineDatas;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.MachinesManager.Services;

public class FakeMachinesManager(IConfiguration configuration, IQueueDataReceiver queueDataReceiver,
    IQueueDataAdder queueDataAdder) : IMachinesManager
{
    private List<MachineForServiceResponse> _machines = [];
    private MachineDataValueType[] _valueTypes = Enum.GetValues<MachineDataValueType>();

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

    public async Task StartRunning(CancellationToken stoppingToken)
    {
        throw new NotImplementedException();
    }
}