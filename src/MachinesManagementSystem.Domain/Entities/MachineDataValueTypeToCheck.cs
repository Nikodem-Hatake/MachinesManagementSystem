using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Domain.Entities;

public class MachineDataValueTypeToCheck
{
    [Key]
    public Guid Id { get; set; }
    public Guid MachineId { get; set; }
    public double MaxValue { get; set; }
    [Required]
    [MaxLength(100)]
    [MinLength(1)]
    public string Name { get; set; }
    public double MinValue { get; set; }

    public MachineDataValueTypeToCheckForServiceResponse ToForServiceResponse()
    {
        return new()
        {
            MachineId = MachineId,
            MachineDataValueTypeToCheckId = Id,
            MachineDataValueTypeToCheckMaxValue = MaxValue,
            MachineDataValueTypeToCheckMinValue = MinValue
        };
    }

    public MachineDataValueTypeToCheckResponse ToResponse()
    {
        return new()
        {
            MachineDataValueTypeToCheckId = Id,
            MachineDataValueTypeToCheckName = Name,
            MachineDataValueTypeToCheckMachineId = MachineId,
            MachineDataValueTypeToCheckMaxValue = MaxValue,
            MachineDataValueTypeToCheckMinValue = MinValue
        };
    }
}