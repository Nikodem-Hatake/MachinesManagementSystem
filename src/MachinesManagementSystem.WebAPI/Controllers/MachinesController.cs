using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.WebAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace MachinesManagementSystem.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MachinesController(IMachinesService machinesService, IQueueMachineChangesSender 
    queueMachineChangesSender) : ControllerBase
{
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
        return Ok();
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> PutMachineUpdate(MachineUpdateRequest machineUpdateRequest)
    {
        if(!await machinesService.UpdateMachine(machineUpdateRequest))
        {
            return BadRequest();
        }

        await queueMachineChangesSender.SendMachineChanges(new()
        {
            MachineChangeType = MachineChangeType.updateMachine,
            ObjectJSON = JsonSerializer.Serialize(machineUpdateRequest)
        });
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
        return Ok();
    }
}