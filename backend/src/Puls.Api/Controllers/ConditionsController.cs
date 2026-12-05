using Microsoft.AspNetCore.Mvc;

using Puls.Api.Contracts;
using Puls.Api.Services;

namespace Puls.Api.Controllers;

[Route("api/conditions")]
[ApiController]
public class ConditionsController(IPulsService pulsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ConditionResponse>>> GetAll()
    {
        return Ok(await pulsService.GetAllConditionsAsync());
    }
}
