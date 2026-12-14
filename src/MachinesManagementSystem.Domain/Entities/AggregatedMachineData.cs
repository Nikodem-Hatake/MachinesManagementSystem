using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MachinesManagementSystem.Domain.Entities;

public class AggregatedMachineData
{
    public MachineDataValueType AggregatedMachineDataValueType { get; set; }
    public DateTime AggregationDateTime { get; set; }
    public AggregationDuration AggregationDuration { get; set; }
    public double Avg { get; set; }
    [Key]
    public Guid Id { get; set; }
    public Guid MachineId { get; set; }
    public double Max { get; set; }
    public double Min { get; set; }

    public AggregatedMachineDataResponse ToResponse()
    {
        return new()
        {
            Avg = Avg,
            AggregatedMachineDataValueType = AggregatedMachineDataValueType,
            Max = Max,
            Min = Min
        };
    }
}