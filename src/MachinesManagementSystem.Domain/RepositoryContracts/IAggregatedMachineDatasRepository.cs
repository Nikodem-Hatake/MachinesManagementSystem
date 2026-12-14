using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Domain.RepositoryContracts;

public interface IAggregatedMachineDatasRepository
{
    Task AddAggregatedMachineData(AggregatedMachineData aggregatedMachineData);
    Task<AggregatedMachineData?> GetAggregatedMachineData(DateTime aggregationDateTime,
        AggregationDuration aggregationDuration, Guid machineId, MachineDataValueType valueType);
}