using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Shared.DTO.MachineDatas;

public class MachineDataAddRequest
{
    public DateTime CollectedAtDate { get; set; }
    public Guid MachineId { get; set; }
    public double Value { get; set; }
    public Guid MachineValueTypeToCheckId { get; set; }
}