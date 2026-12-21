using MachinesManagementSystem.Core.Helpers;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;

namespace MachinesManagementSystem.Core.Services;

public class MachinesService(IMachinesRepository machinesRepository) : IMachinesService
{
    public async Task<Machine?> AddMachine(MachineAddRequest machineAddRequest)
    {
        var machine = new Machine()
        {
            ConnectionStatus = ConnectionStatus.disconnected,
            Id = Guid.NewGuid(),
            IpAddress = machineAddRequest.IpAddress,
            MachineValueTypesToCheck = [],
            Name = machineAddRequest.MachineName
        };
        if(!ValidationHelper.IsObjectValid(machine))
        {
            return null;
        }

        if(!await machinesRepository.AddMachine(machine))
        {
            return null;
        }
        return machine;
    }

    public async Task<bool> DeleteMachine(MachineDeleteRequest machineDeleteRequest)
    {
        return await machinesRepository.DeleteMachine(machineDeleteRequest.MachineId);
    }

    public async Task<List<MachineForServiceResponse>> GetMachinesForService()
    {
        var machines = await machinesRepository.GetMachinesForService();
        return machines.Select(x => x.ToForServiceResponse()).ToList();
    }

    public async Task<List<MachineResponse>> GetMachinesForUser()
    {
        var machines = await machinesRepository.GetMachinesForUser();
        return machines.Select(x => x.ToResponse()).ToList();
    }

    public async Task<MachineResponse?> UpdateMachine(MachineUpdateRequest machineUpdateRequest)
    {
        var machine = new Machine()
        {
            ConnectionStatus = ConnectionStatus.connected,
            Id = machineUpdateRequest.MachineId,
            IpAddress = machineUpdateRequest.IpAddress,
            MachineValueTypesToCheck = [],
            Name = machineUpdateRequest.MachineName
        };
        if(!ValidationHelper.IsObjectValid(machine))
        {
            return null;
        }

        var machineUpdated = await machinesRepository.UpdateMachine(machine);
        if(machineUpdated is null)
        {
            return null;
        }
        return machineUpdated.ToResponse();
    }

    public async Task<bool> UpdateMachineConnectionStatus
        (MachineConnectionUpdateRequest machineConnectionUpdateRequest)
    {
        return await machinesRepository.UpdateMachineConnectionStatus(machineConnectionUpdateRequest.MachineId,
            machineConnectionUpdateRequest.ConnectionStatus);
    }
}