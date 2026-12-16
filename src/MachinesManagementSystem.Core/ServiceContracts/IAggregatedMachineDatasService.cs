using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;

namespace MachinesManagementSystem.Core.ServiceContracts;

public interface IAggregatedMachineDatasService
{
    Task<AggregatedMachineDatasForMachineResponse?> GetAggregatedMachineDatasForMachine
        (AggregatedMachineDatasForMachineRequest request);
    Task GetLatestAggregatedMachineDatasForEveryMachine();
    Task GetLatestAggregatedMachineDatasForMachine(Guid machineId);
}