using MachinesManagementSystem.Core.Hubs;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.HubClients;
using MachinesManagementSystem.WebAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Text.Json;

namespace MachinesManagementSystem.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MachinesController(IMachinesService machinesService, IQueueMachineChangesSender 
    queueMachineChangesSender, IHubContext<MachinesManagementHub, IMachinesManagementHubClient> 
    machinesManagementHub) : ControllerBase
{
    [Authorize]
    [HttpDelete]
    public async Task<IActionResult> DeleteMachine(MachineDeleteRequest machineDeleteRequest)
    {
        if(!await machinesService.DeleteMachine(machineDeleteRequest))
        {
            return BadRequest();
        }

        await queueMachineChangesSender.SendMachineChanges(new()
        {
            MachineChangeType = MachineChangeType.deleteMachine,
            ObjectJSON = JsonSerializer.Serialize(machineDeleteRequest)
        });
        await machinesManagementHub.Clients.All.OnMachineDeleted(machineDeleteRequest);
        return Ok();
    }

    [ServiceFilter<APIKeyAuthorizationFilter>]
    [HttpGet("forService")]
    public async Task<ActionResult<List<MachineForServiceResponse>>> GetMachinesForService()
    {
        return Ok(await machinesService.GetMachinesForService());
    }
    
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<MachineResponse>>> GetMachinesForUser()
    {
        return Ok(await machinesService.GetMachinesForUser());
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> PostMachine(MachineAddRequest machineAddRequest)
    {
        var machine = await machinesService.AddMachine(machineAddRequest);
        if(machine is null)
        {
            return BadRequest();
        }

        await queueMachineChangesSender.SendMachineChanges(new()
        {
            MachineChangeType = MachineChangeType.connectNewMachine,
            ObjectJSON = JsonSerializer.Serialize(machine.ToForServiceResponse())
        });
        await machinesManagementHub.Clients.All.OnMachineAdded(machine.ToResponse());
        return Ok();
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> PutMachineUpdate(MachineUpdateRequest machineUpdateRequest)
    {
        var machine = await machinesService.UpdateMachine(machineUpdateRequest);
        if(machine is null)
        {
            return BadRequest();
        }

        await queueMachineChangesSender.SendMachineChanges(new()
        {
            MachineChangeType = MachineChangeType.updateMachine,
            ObjectJSON = JsonSerializer.Serialize(machineUpdateRequest)
        });
        await machinesManagementHub.Clients.All.OnMachineUpdated(machine);
        return Ok();
    }

    [ServiceFilter<APIKeyAuthorizationFilter>]
    [HttpPut("connectionUpdate")]
    public async Task<IActionResult> PutMachineConnectionUpdate(MachineConnectionUpdateRequest 
        machineConnectionUpdateRequest)
    {
        if(!await machinesService.UpdateMachineConnectionStatus(machineConnectionUpdateRequest))
        {
            return BadRequest();
        }
        await machinesManagementHub.Clients.All.OnMachineConnectionUpdated(machineConnectionUpdateRequest);
        return Ok();
    }
}