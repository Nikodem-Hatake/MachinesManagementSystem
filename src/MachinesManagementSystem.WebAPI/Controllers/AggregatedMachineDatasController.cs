using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.Enums;
using MachinesManagementSystem.Shared.Validators;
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
    [HttpGet("{machineId:guid}/{aggregationDateTime:datetime}/{aggregationDuration}/{howMany:int}")]
    public async Task<IActionResult> GetAggregatedMachineDatasForMachine(Guid machineId, 
        DateTime aggregationDateTime, [EnumValidator(typeof(AggregationDuration))] 
        AggregationDuration aggregationDuration, int howMany)
    {
        var response = await aggregatedMachineDatasService.GetAggregatedMachineDatasForMachine(new()
        {
            AggregationDateTime = aggregationDateTime,
            AggregationDuration = aggregationDuration,
            HowMany = howMany,
            MachineId = machineId
        });
        if(response is null)
        {
            return BadRequest();
        }
        return Ok(response);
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