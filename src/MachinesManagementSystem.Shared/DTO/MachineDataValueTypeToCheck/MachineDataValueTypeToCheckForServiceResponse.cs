namespace MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;

public class MachineDataValueTypeToCheckForServiceResponse
{
    public Guid MachineId { get; set; }
    public Guid MachineDataValueTypeToCheckId { get; set; }
    public double MachineDataValueTypeToCheckMaxValue { get; set; }
    public double MachineDataValueTypeToCheckMinValue { get; set; }
}