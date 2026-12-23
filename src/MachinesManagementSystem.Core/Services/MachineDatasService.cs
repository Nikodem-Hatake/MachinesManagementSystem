using MachinesManagementSystem.Core.Helpers;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.DTO.MachineDatas;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MachinesManagementSystem.Core.Services;

public class MachineDatasService(IMachineDatasRepository machineDatasRepository,
    ILogger<MachineDatasService> logger) : IMachineDatasService
{
    public async Task<bool> AddMachineData(MachineDataAddRequest machineDataAddRequest)
    {
        logger.LogInformation("Adding machine data for machine with id {machineId} collected at {collectedAtDateTime}",
            machineDataAddRequest.MachineId, machineDataAddRequest.CollectedAtDate);
        var machineData = new MachineData()
        {
            CollectedAtDate = machineDataAddRequest.CollectedAtDate,
            Id = Guid.NewGuid(),
            MachineId = machineDataAddRequest.MachineId,
            MachineValueTypeToCheckId = machineDataAddRequest.MachineValueTypeToCheckId,
            Value = machineDataAddRequest.Value
        };
        if(!ValidationHelper.IsObjectValid(machineData))
        {
            logger.LogWarning("Invalid machine data add request for {machineDataAddRequest}",
                JsonSerializer.Serialize(machineDataAddRequest));
        }

        if(await machineDatasRepository.AddMachineData(machineData))
        {
            logger.LogInformation("Added machine data for machine with id {machineId} collected at {collectedAtDateTime}",
                machineDataAddRequest.MachineId, machineDataAddRequest.CollectedAtDate);
            return true;
        }

        logger.LogWarning("Can't add machine data for machine with id {machineId} collected at {collectedAtDateTime}",
            machineDataAddRequest.MachineId, machineDataAddRequest.CollectedAtDate);
        return false;
    }
}