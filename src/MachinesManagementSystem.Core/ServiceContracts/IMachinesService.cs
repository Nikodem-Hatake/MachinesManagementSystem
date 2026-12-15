using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Shared.DTO.Machines;

namespace MachinesManagementSystem.Core.ServiceContracts;

public interface IMachinesService
{
    Task<Machine?> AddMachine(MachineAddRequest machineAddRequest);
    Task<List<MachineResponse>> GetMachinesForUser();
    Task<List<MachineForServiceResponse>> GetMachinesForService();
    Task<bool> UpdateMachine(MachineUpdateRequest machineUpdateRequest);
    Task<bool> UpdateMachineConnectionStatus(MachineConnectionUpdateRequest machineConnectionUpdateRequest);
}