namespace MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;

public class MachineDataValueTypeToCheckResponse
{
    public Guid MachineDataValueTypeToCheckId { get; set; }
    public string MachineDataValueTypeToCheckName { get; set; }
    public Guid MachineDataValueTypeToCheckMachineId { get; set; }
    public double MachineDataValueTypeToCheckMaxValue { get; set; }
    public double MachineDataValueTypeToCheckMinValue { get; set; }
}