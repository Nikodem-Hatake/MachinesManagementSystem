using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;

namespace MachinesManagementSystem.Shared.DTO.Machines;

public class MachineResponse
{
    public Guid MachineId { get; set; }
    public string MachineName { get; set; }
    public List<MachineDataValueTypeToCheckResponse> MachineValueTypesToCheck { get; set; }
}