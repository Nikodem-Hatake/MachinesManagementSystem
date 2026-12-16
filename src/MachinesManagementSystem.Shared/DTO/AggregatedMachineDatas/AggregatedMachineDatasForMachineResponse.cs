using MachinesManagementSystem.Shared.DTO.Machines;

namespace MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;

public class AggregatedMachineDatasForMachineResponse
{
    public List<AggregatedMachineDataForDateTimeResponse> AggregatedMachineDatasForDateTimes { get; set; }
    public Guid MachineId { get; set; }
}