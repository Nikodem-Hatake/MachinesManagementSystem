using MachinesManagementSystem.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;

public class AggregatedMachineDatasForMachineRequest
{
    [Required]
    public DateTime? AggregationDateTime { get; set; }
    [Required]
    public AggregationDuration? AggregationDuration { get; set; }
    [Range(1, 10)]
    [Required]
    public int? HowMany { get; set; }
    [Required]
    public Guid? MachineId { get; set; }
}