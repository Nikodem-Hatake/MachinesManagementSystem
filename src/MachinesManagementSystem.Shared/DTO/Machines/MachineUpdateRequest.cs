using MachinesManagementSystem.Shared.Validators;
using MachinesManagementSystem.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Shared.DTO.Machines;

public class MachineUpdateRequest
{
    [EnumValidator(typeof(MachineDataValueType))]
    public MachineDataValueType? DataValueType { get; set; }
    public bool IsDataValueTypeNeedsToBeRemovedFromChecking { get; set; }
    [IpAddressValidator]
    [MaxLength(15)]
    [MinLength(7)]
    [Required]
    public string IpAddress { get; set; }
    public Guid MachineId { get; set; }
    [MaxLength(100)]
    [MinLength(3)]
    [Required]
    public string MachineName { get; set; }
}