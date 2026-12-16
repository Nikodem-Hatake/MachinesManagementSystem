using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;

namespace MachinesManagementSystem.Core.Services;

public class MachineDataValueTypesToCheckService(IMachineDataValueTypesToCheckRepository
    machineDataValueTypesToCheckRepository) : IMachineDataValueTypesToCheckService
{
    public async Task<MachineDataValueTypeToCheckForServiceResponse?> AddMachineDataValueTypeToCheck
        (MachineDataValueTypeToCheckAddRequest machineDataValueTypeToCheckAddRequest)
    {
        if(machineDataValueTypeToCheckAddRequest.MaxValue < machineDataValueTypeToCheckAddRequest.MinValue)
        {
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
        if(!await machineDataValueTypesToCheckRepository.AddMachineDataValueTypeToCheck
            (machineDataValueTypeToCheck))
        {
            return null;
        }
        return machineDataValueTypeToCheck.ToForServiceResponse();
    }

    public async Task<bool> RemoveMachineDataValueTypeToCheck
        (MachineDataValueTypeToCheckRemoveRequest machineDataValueTypeToCheckRemoveRequest)
    {
        return await machineDataValueTypesToCheckRepository.RemoveMachineDataValueTypeToCheck
            (machineDataValueTypeToCheckRemoveRequest.MachineDataValueTypeToCheckId);
    }
}