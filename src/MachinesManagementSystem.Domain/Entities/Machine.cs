using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using MachinesManagementSystem.Shared.Validators;
using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Domain.Entities;

public class Machine
{
    public ConnectionStatus ConnectionStatus { get; set; }
    [Key]
    public Guid Id { get; set; }
    [IpAddressValidator]
    [MaxLength(15)]
    [MinLength(7)]
    [Required]
    public string IpAddress { get; set; }
    [MaxLength(100)]
    [MinLength(3)]
    [Required]
    public string Name { get; set; }
    public virtual ICollection<MachineValueTypeToCheck> MachineValueTypesToCheck { get; set; }

    public MachineForServiceResponse ToForServiceResponse()
    {
        return new()
        {
            IpAddress = IpAddress,
            MachineId = Id,
            ValueTypesToCheck = MachineValueTypesToCheck.Select(x => x.ValueTypeToCheck).ToList()
        };
    }

    public MachineResponse ToResponse()
    {
        return new()
        {
            MachineId = Id,
            MachineName = Name
        };
    }
}