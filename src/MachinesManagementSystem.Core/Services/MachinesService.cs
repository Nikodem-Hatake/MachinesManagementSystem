using MachinesManagementSystem.Core.Helpers;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MachinesManagementSystem.Core.Services;

public class MachinesService(IMachinesRepository machinesRepository,
    ILogger<MachinesService> logger) : IMachinesService
{
    public async Task<Machine?> AddMachine(MachineAddRequest machineAddRequest)
    {
        logger.LogInformation("Adding machine named {machineName}", machineAddRequest.MachineName);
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
            logger.LogWarning("Invalid machine add request for {machineAddRequest}", JsonSerializer
                .Serialize(machineAddRequest));
            return null;
        }

        if(!await machinesRepository.AddMachine(machine))
        {
            logger.LogWarning("Can't add machine with machine add request as: {machineAddRequest}", 
                JsonSerializer.Serialize(machineAddRequest));
            return null;
        }
        logger.LogInformation("Added machine with name {machineName}", machine.Name);
        return machine;
    }

    public async Task<bool> DeleteMachine(MachineDeleteRequest machineDeleteRequest)
    {
        logger.LogInformation("Deleting machine with id {machineId}", machineDeleteRequest.MachineId);
        if(await machinesRepository.DeleteMachine(machineDeleteRequest.MachineId))
        {
            logger.LogInformation("Deleted machine with id {machineId}", machineDeleteRequest.MachineId);
            return true;
        }

        logger.LogWarning("Can't delete machine with id {machineId}", machineDeleteRequest.MachineId);
        return false;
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
        logger.LogInformation("Updating machine with id {machineId}", machineUpdateRequest.MachineId);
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
            logger.LogWarning("Invalid machine update request for {machineUpdateRequest}",
                JsonSerializer.Serialize(machineUpdateRequest));
            return null;
        }

        var machineUpdated = await machinesRepository.UpdateMachine(machine);
        if(machineUpdated is null)
        {
            logger.LogWarning("Can't update machine with machine update request as: {machineUpdateRequest}",
                JsonSerializer.Serialize(machineUpdateRequest));
            return null;
        }
        logger.LogInformation("Updated machine with id {machineId}", machine.Id);
        return machineUpdated.ToResponse();
    }

    public async Task<bool> UpdateMachineConnectionStatus
        (MachineConnectionUpdateRequest machineConnectionUpdateRequest)
    {
        logger.LogInformation("Updating machine connection status for machine with id {machineId}",
            machineConnectionUpdateRequest.MachineId);
        if(await machinesRepository.UpdateMachineConnectionStatus(machineConnectionUpdateRequest.MachineId,
            machineConnectionUpdateRequest.ConnectionStatus))
        {
            logger.LogInformation("Updated machine connection status for machine with id {machineId}",
                machineConnectionUpdateRequest.MachineId);
            return true;
        }

        logger.LogWarning("Can't update connection status for machine with id {machineId}",
            machineConnectionUpdateRequest.MachineId);
        return false;
    }
}