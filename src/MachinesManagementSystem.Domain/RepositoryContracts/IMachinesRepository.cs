using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Domain.RepositoryContracts;

public interface IMachinesRepository
{
    Task<bool> AddMachine(Machine machine);
    Task<List<Machine>> GetMachinesForService();
    Task<bool> UpdateMachine(Machine machine, MachineDataValueType? valueType, bool removeValueType);
    Task<bool> UpdateMachineConnectionStatus(Guid machineId, ConnectionStatus connectionStatus);
}