using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Domain.RepositoryContracts;

public interface IMachinesRepository
{
    Task<bool> AddMachine(Machine machine);
    Task<Machine?> GetMachine(Guid machineId);
    Task<List<Machine>> GetMachines();
    Task<bool> UpdateMachine(Machine machine, MachineDataValueType? valueType, bool removeValueType);
    Task<bool> UpdateMachineConnectionStatus(Guid machineId, ConnectionStatus connectionStatus);
}