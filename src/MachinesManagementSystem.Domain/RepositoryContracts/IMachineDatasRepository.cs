using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Domain.RepositoryContracts;

public interface IMachineDatasRepository
{
    Task<bool> AddMachineData(MachineData machineData);
    Task<List<MachineData>> GetMachineDatasForAggregation(DateTime startDate, DateTime endDate, 
        Guid machineId, MachineDataValueType machineDataValueType);
}