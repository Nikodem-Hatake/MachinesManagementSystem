using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;

public class AggregatedMachineDataResponse
{
    public double Avg { get; set; }
    public MachineDataValueType AggregatedMachineDataValueType { get; set; }
    public double Max { get; set; }
    public double Min { get; set; }
}