using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Domain.RepositoryContracts;

public interface IMachinesRepository
{
    Task<bool> AddMachine(Machine machine);
    Task<bool> DeleteMachine(Guid machineId);
    Task<Machine?> GetMachine(Guid machineId);
    Task<List<Machine>> GetMachinesForService();
    Task<List<Machine>> GetMachinesForUser();
    Task<Machine?> UpdateMachine(Machine machine);
    Task<bool> UpdateMachineConnectionStatus(Guid machineId, ConnectionStatus connectionStatus);
}