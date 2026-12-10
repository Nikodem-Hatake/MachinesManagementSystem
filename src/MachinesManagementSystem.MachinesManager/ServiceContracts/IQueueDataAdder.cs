using MachinesManagementSystem.Shared.DTO.MachineDatas;
using MachinesManagementSystem.Shared.DTO.Machines;

namespace MachinesManagementSystem.MachinesManager.ServiceContracts;

public interface IQueueDataAdder
{
    Task SendDataToMachineChangesQueue(string message);
    Task SendDataToMachineDatasQueue(string message);
}