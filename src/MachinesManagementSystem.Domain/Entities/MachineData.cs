using MachinesManagementSystem.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Domain.Entities;

public class MachineData
{
    public DateTime CollectedAtDate { get; set; }
    [Key]
    public Guid Id { get; set; }
    public Guid MachineId { get; set; }
    public Guid MachineValueTypeToCheckId { get; set; }
    public double Value { get; set; }
}