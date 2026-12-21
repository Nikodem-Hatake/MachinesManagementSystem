using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Shared.DTO.Machines;

public class MachineResponse
{
    public ConnectionStatus MachineConnectionStatus { get; set; }
    public Guid MachineId { get; set; }
    public string MachineIpAddress { get; set; }
    public string MachineName { get; set; }
    public List<MachineDataValueTypeToCheckResponse> MachineValueTypesToCheck { get; set; }
}