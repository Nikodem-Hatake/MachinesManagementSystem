using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;

public class AggregatedMachineDataForDateTimeResponse
{
    public DateTime AggregationDateTime { get; set; }
    public List<AggregatedMachineDataResponse> AggregatedMachineDatas { get; set; }
}