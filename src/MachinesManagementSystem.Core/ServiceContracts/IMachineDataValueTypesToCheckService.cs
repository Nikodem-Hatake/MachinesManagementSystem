using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;

namespace MachinesManagementSystem.Core.ServiceContracts;

public interface IMachineDataValueTypesToCheckService
{
    Task<MachineDataValueTypeToCheckForServiceResponse?> AddMachineDataValueTypeToCheck
        (MachineDataValueTypeToCheckAddRequest machineDataValueTypeToCheckAddRequest);
    Task<bool> RemoveMachineDataValueTypeToCheck(MachineDataValueTypeToCheckRemoveRequest
        machineDataValueTypeToCheckRemoveRequest);
}