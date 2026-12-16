using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;

public class MachineDataValueTypeToCheckAddRequest
{
    public Guid MachineId { get; set; }
    [Required]
    public string MachineDataValueTypeToCheckName { get; set; }
    public double MaxValue { get; set; }
    public double MinValue { get; set; }
}