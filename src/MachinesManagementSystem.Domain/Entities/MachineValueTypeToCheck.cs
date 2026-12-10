using MachinesManagementSystem.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace MachinesManagementSystem.Domain.Entities;

[PrimaryKey(nameof(MachineId), nameof(ValueTypeToCheck))]
public class MachineValueTypeToCheck
{
    public Guid MachineId { get; set; }
    public MachineDataValueType ValueTypeToCheck { get; set; }
}