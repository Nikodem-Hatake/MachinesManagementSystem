using MachinesManagementSystem.Shared.DTO.MachineDatas;

namespace MachinesManagementSystem.MachinesManager.ServiceContracts;

public interface ISqLiteDatabaseService
{
    Task AddMachineData(string machineDataJSON);
    void EnsureDatabaseCreated();
    Task SendUnsendedMachineDataToQueue(IQueueDataAdder queueDataAdder);
}