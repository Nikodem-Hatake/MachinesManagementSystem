using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Shared.DTO.Machines;

namespace MachinesManagementSystem.Core.ServiceContracts;

public interface IMachinesService
{
    Task<Machine?> AddMachine(MachineAddRequest machineAddRequest);
    Task<bool> DeleteMachine(MachineDeleteRequest machineDeleteRequest);
    Task<List<MachineForServiceResponse>> GetMachinesForService();
    Task<List<MachineResponse>> GetMachinesForUser();
    Task<MachineResponse?> UpdateMachine(MachineUpdateRequest machineUpdateRequest);
    Task<bool> UpdateMachineConnectionStatus(MachineConnectionUpdateRequest machineConnectionUpdateRequest);
}