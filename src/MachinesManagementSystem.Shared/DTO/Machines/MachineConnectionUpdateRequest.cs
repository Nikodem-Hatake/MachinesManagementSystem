using MachinesManagementSystem.Shared.Enums;
using MachinesManagementSystem.Shared.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace MachinesManagementSystem.Shared.DTO.Machines;

public class MachineConnectionUpdateRequest
{
    [EnumValidator(typeof(ConnectionStatus))]
    public ConnectionStatus ConnectionStatus { get; set; }
    public Guid MachineId { get; set; }
}