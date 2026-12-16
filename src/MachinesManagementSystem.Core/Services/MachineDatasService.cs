using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.DTO.MachineDatas;

namespace MachinesManagementSystem.Core.Services;

public class MachineDatasService(IMachineDatasRepository machineDatasRepository) : IMachineDatasService
{
    public async Task<bool> AddMachineData(MachineDataAddRequest machineDataAddRequest)
    {
        var machineData = new MachineData()
        {
            CollectedAtDate = machineDataAddRequest.CollectedAtDate,
            Id = Guid.NewGuid(),
            MachineId = machineDataAddRequest.MachineId,
            MachineValueTypeToCheckId = machineDataAddRequest.MachineValueTypeToCheckId,
            Value = machineDataAddRequest.Value
        };
        return await machineDatasRepository.AddMachineData(machineData);
    }
}