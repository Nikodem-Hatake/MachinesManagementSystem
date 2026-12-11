using MachinesManagementSystem.Shared.DTO.MachineDatas;

namespace MachinesManagementSystem.Core.ServiceContracts;

public interface IMachineDatasService
{
    Task<bool> AddMachineData(MachineDataAddRequest machineDataAddRequest);
}