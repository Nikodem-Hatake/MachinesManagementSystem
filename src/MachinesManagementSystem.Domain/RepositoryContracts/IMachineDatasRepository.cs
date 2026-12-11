using MachinesManagementSystem.Domain.Entities;

namespace MachinesManagementSystem.Domain.RepositoryContracts;

public interface IMachineDatasRepository
{
    Task<bool> AddMachineData(MachineData machineData);
}