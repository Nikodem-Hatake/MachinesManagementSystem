using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace MachinesManagementSystem.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MachineDataValueTypesToCheckController(IMachineDataValueTypesToCheckService 
    machineDataValueTypesToCheckService, IQueueMachineChangesSender queueMachineChangesSender) : ControllerBase
{
    [Authorize]
    [HttpDelete]
    public async Task<IActionResult> DeleteMachineDataValueTypeToCheck(MachineDataValueTypeToCheckRemoveRequest
        machineDataValueTypeToCheckRemoveRequest)
    {
        if(!await machineDataValueTypesToCheckService.RemoveMachineDataValueTypeToCheck
            (machineDataValueTypeToCheckRemoveRequest))
        {
            return BadRequest();
        }

        await queueMachineChangesSender.SendMachineChanges(new()
        {
            MachineChangeType = MachineChangeType.removeMachineValueTypeToCheck,
            ObjectJSON = JsonSerializer.Serialize(machineDataValueTypeToCheckRemoveRequest)
        });
        return Ok();
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> PostAddMachineDataValueTypeToCheck(MachineDataValueTypeToCheckAddRequest
        machineDataValueTypeToCheckAddRequest)
    {
        var result = await machineDataValueTypesToCheckService.AddMachineDataValueTypeToCheck
            (machineDataValueTypeToCheckAddRequest);
        if(result is null)
        {
            return BadRequest();
        }

        await queueMachineChangesSender.SendMachineChanges(new()
        {
            MachineChangeType = MachineChangeType.addMachineValueTypeToCheck,
            ObjectJSON = JsonSerializer.Serialize(result)
        });
        return Ok();
    }
}