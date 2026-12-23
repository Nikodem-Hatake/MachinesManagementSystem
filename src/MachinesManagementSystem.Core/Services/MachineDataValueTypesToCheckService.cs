using MachinesManagementSystem.Core.Helpers;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.DTO.Machines;
using Microsoft.Extensions.Logging;
using System.Reflection.PortableExecutable;
using System.Text.Json;

namespace MachinesManagementSystem.Core.Services;

public class MachineDataValueTypesToCheckService(IMachineDataValueTypesToCheckRepository
    machineDataValueTypesToCheckRepository, ILogger<MachineDataValueTypesToCheckService> logger) 
    : IMachineDataValueTypesToCheckService
{
    public async Task<MachineDataValueTypeToCheck?> AddMachineDataValueTypeToCheck
        (MachineDataValueTypeToCheckAddRequest machineDataValueTypeToCheckAddRequest)
    {
        logger.LogInformation("Adding machine data value type to check named {name}",
            machineDataValueTypeToCheckAddRequest.MachineDataValueTypeToCheckName);
        if(machineDataValueTypeToCheckAddRequest.MaxValue < machineDataValueTypeToCheckAddRequest.MinValue)
        {
            logger.LogWarning("Can't add machine data value type to check: min value is larger than max value for type named {name}",
                machineDataValueTypeToCheckAddRequest.MachineDataValueTypeToCheckName);
            return null;
        }

        var machineDataValueTypeToCheck = new MachineDataValueTypeToCheck()
        {
            Id = Guid.NewGuid(),
            MachineId = machineDataValueTypeToCheckAddRequest.MachineId,
            MaxValue = machineDataValueTypeToCheckAddRequest.MaxValue,
            MinValue = machineDataValueTypeToCheckAddRequest.MinValue,
            Name = machineDataValueTypeToCheckAddRequest.MachineDataValueTypeToCheckName
        };
        if(!ValidationHelper.IsObjectValid(machineDataValueTypeToCheck))
        {
            logger.LogWarning("Invalid machine data value type to check add request for {machineDataValueTypeToCheckAddRequest}", 
                JsonSerializer.Serialize(machineDataValueTypeToCheckAddRequest));
            return null;
        }

        if(!await machineDataValueTypesToCheckRepository.AddMachineDataValueTypeToCheck
            (machineDataValueTypeToCheck))
        {
            logger.LogWarning("Can't add machine data value type to check with add request as: {machineDataValueTypeToCheckAddRequest}",
                JsonSerializer.Serialize(machineDataValueTypeToCheckAddRequest));
            return null;
        }

        logger.LogInformation("Added machine data value type to check with name {name}",
            machineDataValueTypeToCheckAddRequest.MachineDataValueTypeToCheckName);
        return machineDataValueTypeToCheck;
    }

    public async Task<bool> RemoveMachineDataValueTypeToCheck
        (MachineDataValueTypeToCheckRemoveRequest machineDataValueTypeToCheckRemoveRequest)
    {
        logger.LogInformation("Deleting machine data value type to check with id {machineDataValueTypeToCheckId}",
            machineDataValueTypeToCheckRemoveRequest.MachineDataValueTypeToCheckId);
        if(await machineDataValueTypesToCheckRepository.RemoveMachineDataValueTypeToCheck
            (machineDataValueTypeToCheckRemoveRequest.MachineDataValueTypeToCheckId))
        {
            logger.LogInformation("Deleted machine data value type to check with id {machineDataValueTypeToCheckId}",
                machineDataValueTypeToCheckRemoveRequest.MachineDataValueTypeToCheckId);
            return true;
        }

        logger.LogWarning("Can't delete machine data value type to check with id {machineDataValueTypeToCheckId}",
            machineDataValueTypeToCheckRemoveRequest.MachineDataValueTypeToCheckId);
        return false;
    }
}