using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Shared.DTO.MachineDatas;
using MachinesManagementSystem.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace MachinesManagementSystem.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MachineDatasController(IMachineDatasService machineDatasService) : ControllerBase
{
    [ServiceFilter<APIKeyAuthorizationFilter>]
    [HttpPost]
    public async Task<IActionResult> PostMachineData(MachineDataAddRequest machineDataAddRequest)
    {
        if(!await machineDatasService.AddMachineData(machineDataAddRequest))
        {
            return BadRequest();
        }
        return Ok();
    }
}