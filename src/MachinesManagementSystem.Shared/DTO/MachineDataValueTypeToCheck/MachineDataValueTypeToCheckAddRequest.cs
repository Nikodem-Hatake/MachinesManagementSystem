using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;

public class MachineDataValueTypeToCheckAddRequest
{
    public Guid MachineId { get; set; }
    [Required]
    [MaxLength(100)]
    [MinLength(1)]
    public string MachineDataValueTypeToCheckName { get; set; }
    public double MaxValue { get; set; }
    public double MinValue { get; set; }
}