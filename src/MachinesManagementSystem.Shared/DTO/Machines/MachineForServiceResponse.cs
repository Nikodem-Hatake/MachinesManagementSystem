using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Shared.DTO.Machines;

public class MachineForServiceResponse
{
    public string IpAddress { get; set; }
    public Guid MachineId { get; set; }
    public List<MachineDataValueTypeToCheckForServiceResponse> ValueTypesToCheck { get; set; }
}