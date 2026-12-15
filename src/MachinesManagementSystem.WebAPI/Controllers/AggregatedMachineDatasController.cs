using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.WebAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MachinesManagementSystem.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AggregatedMachineDatasController(IAggregatedMachineDatasService aggregatedMachineDatasService) 
    : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAggregatedMachineDatasForMachine
        (AggregatedMachineDatasForMachineRequest request)
    {
        var response = await aggregatedMachineDatasService.GetAggregatedMachineDatasForMachine(request);
        if(response is null)
        {
            return BadRequest();
        }
        return Ok(response);
    }

    [Authorize]
    [HttpGet("latest/{machineId:guid}")]
    public async Task<IActionResult> GetLatestAggregatedMachineDatasForMachine(Guid machineId)
    {
        var response = await aggregatedMachineDatasService.GetLatestAggregatedMachineDatasForMachine(machineId);
        if(response is null)
        {
            return BadRequest();
        }
        return Ok(response);
    }

    [Authorize]
    [HttpGet("latest")]
    public async Task<ActionResult<List<AggregatedMachineDatasForMachineResponse>>> 
        GetLatestAggregatedMachineDatasForMachines()
    {
        return Ok(await aggregatedMachineDatasService.GetLatestAggregatedMachineDatasForEveryMachine());
    }

    [ServiceFilter<APIKeyAuthorizationFilter>]
    [HttpGet("latest/forService")]
    public async Task<ActionResult<List<AggregatedMachineDatasForMachineResponse>>> 
        GetLatestAggregatedMachineDatasForMachinesForService()
    {
        await aggregatedMachineDatasService.GetLatestAggregatedMachineDatasForEveryMachine();
        return Ok();
    }
}