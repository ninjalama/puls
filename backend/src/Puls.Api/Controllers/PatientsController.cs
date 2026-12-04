using Microsoft.AspNetCore.Mvc;

using Puls.Api.Contracts;
using Puls.Api.Services;

namespace Puls.Api.Controllers
{
    [Route("api/patients")]
    [ApiController]
    public class PatientsController(IPulsService pulsService) : ControllerBase
    {

        [HttpPost]
        public async Task<ActionResult<PatientResponse>> Create(CreatePatientRequest request)
        {
            var response = await pulsService.CreatePatientAsync(request);

            // TODO: Bytt ut med "CreatedAtAction" + legg til GetPatientById
            return Created($"/api/patients/{response.Id}", response);
        }

        [HttpGet]
        public async Task<ActionResult<List<PatientResponse>>> GetAll()
        {
            var response = await pulsService.GetAllPatientsAsync();
            return Ok(response);
        }
    }
}
