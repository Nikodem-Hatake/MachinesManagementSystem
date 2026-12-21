using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MachinesManagementSystem.Shared.DTO.Machines;

namespace MachinesManagementSystem.Shared.HubClients;

public interface IMachinesManagementHubClient
{
    Task OnMachineAdded(MachineResponse machine);
    Task OnMachineConnectionUpdated(MachineConnectionUpdateRequest machineConnectionUpdateRequest);
    Task OnMachineDataValueTypeToCheckAdded(MachineDataValueTypeToCheckResponse machineDataValueType);
    Task OnMachineDataValueTypeToCheckDeleted(MachineDataValueTypeToCheckRemoveRequest 
        machineDataValueTypeToCheckRemoveRequest);
    Task OnMachineDeleted(MachineDeleteRequest machineDeleteRequest);
    Task OnMachineUpdated(MachineResponse machine);
}