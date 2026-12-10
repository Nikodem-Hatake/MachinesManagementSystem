using MachinesManagementSystem.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MachinesManagementSystem.Shared.DTO.Machines;

public class MachineForServiceResponse
{
    public string IpAddress { get; set; }
    public Guid MachineId { get; set; }
    public List<MachineDataValueType> ValueTypesToCheck { get; set; }
}