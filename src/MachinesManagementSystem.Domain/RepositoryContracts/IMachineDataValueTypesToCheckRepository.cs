using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;

namespace MachinesManagementSystem.Domain.RepositoryContracts;

public interface IMachineDataValueTypesToCheckRepository
{
    Task<bool> AddMachineDataValueTypeToCheck(MachineDataValueTypeToCheck machineDataValueTypeToCheck);
    Task<bool> RemoveMachineDataValueTypeToCheck(Guid machineDataValueTypeToCheckId);
}