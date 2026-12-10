using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Shared.DTO.Machines;

public class MachineConnectionUpdateRequest
{
    public ConnectionStatus ConnectionStatus { get; set; }
    public Guid MachineId { get; set; }
}