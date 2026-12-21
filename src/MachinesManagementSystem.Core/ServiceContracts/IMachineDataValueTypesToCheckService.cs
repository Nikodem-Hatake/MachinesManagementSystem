using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;

namespace MachinesManagementSystem.Core.ServiceContracts;

public interface IMachineDataValueTypesToCheckService
{
    Task<MachineDataValueTypeToCheck?> AddMachineDataValueTypeToCheck
        (MachineDataValueTypeToCheckAddRequest machineDataValueTypeToCheckAddRequest);
    Task<bool> RemoveMachineDataValueTypeToCheck(MachineDataValueTypeToCheckRemoveRequest
        machineDataValueTypeToCheckRemoveRequest);
}