using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;

namespace MachinesManagementSystem.Core.ServiceContracts;

public interface IAggregatedMachineDatasService
{
    Task<AggregatedMachineDatasForMachineResponse?> GetAggregatedMachineDatasForMachine
        (AggregatedMachineDatasForMachineRequest request);
    Task<List<AggregatedMachineDatasForMachineResponse>> GetLatestAggregatedMachineDatasForEveryMachine();
    Task<AggregatedMachineDatasForMachineResponse?> GetLatestAggregatedMachineDatasForMachine(Guid machineId);
}