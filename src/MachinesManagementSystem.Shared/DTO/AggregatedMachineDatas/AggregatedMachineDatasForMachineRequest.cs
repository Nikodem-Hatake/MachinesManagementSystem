using MachinesManagementSystem.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;

public class AggregatedMachineDatasForMachineRequest
{
    public DateTime AggregationDateTime { get; set; }
    public AggregationDuration AggregationDuration { get; set; }
    [Range(1, 10)]
    public int HowMany { get; set; }
    public Guid MachineId { get; set; }
}