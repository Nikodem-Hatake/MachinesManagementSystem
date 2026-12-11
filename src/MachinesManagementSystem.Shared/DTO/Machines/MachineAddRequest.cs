using MachinesManagementSystem.Shared.Validators;
using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Shared.DTO.Machines;

public class MachineAddRequest
{
    [IpAddressValidator]
    [MaxLength(15)]
    [MinLength(7)]
    [Required]
    public string IpAddress { get; set; }
    [MaxLength(100)]
    [MinLength(3)]
    [Required]
    public string MachineName { get; set; }
}