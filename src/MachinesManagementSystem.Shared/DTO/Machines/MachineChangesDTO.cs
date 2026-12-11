using MachinesManagementSystem.Shared.Enums;
using MachinesManagementSystem.Shared.Validators;

namespace MachinesManagementSystem.Shared.DTO.Machines;

public class MachineChangesDTO
{
    [EnumValidator(typeof(MachineChangeType))]
    public MachineChangeType MachineChangeType { get; set; }
    public string ObjectJSON { get; set; }
}