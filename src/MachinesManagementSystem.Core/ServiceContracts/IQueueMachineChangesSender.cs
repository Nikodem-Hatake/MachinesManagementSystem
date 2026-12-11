using MachinesManagementSystem.Shared.DTO.Machines;

namespace MachinesManagementSystem.Core.ServiceContracts;

public interface IQueueMachineChangesSender
{
    Task SendMachineChanges(MachineChangesDTO machineChangesDTO);
}