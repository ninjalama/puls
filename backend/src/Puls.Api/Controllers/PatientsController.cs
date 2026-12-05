using Microsoft.AspNetCore.Mvc;

using Puls.Api.Contracts;
using Puls.Api.Services;

namespace Puls.Api.Controllers
{
    [Route("api/patients")]
    [ApiController]
    public class PatientsController(IPulsService pulsService) : ControllerBase
    {
        [HttpPut("{patientId:guid}/conditions")]
        public async Task<ActionResult<PatientResponse>> UpdateConditions(Guid patientId, UpdatePatientConditionsRequest request)
        {
            var response = await pulsService.UpdatePatientConditionsAsync(patientId, request.ConditionIds);

            if (response is null)
            {
                return NotFound();
            }
            else
            {
                return Ok(Response);
            }
        }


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

        [HttpGet("{patientId:guid}")]
        public async Task<ActionResult<PatientResponse>> GetById(Guid patientId)
        {
            var patientResponse = await pulsService.GetPatientByIdAsync(patientId);
            if (patientResponse is null)
            {
                return NotFound();
            }
            else
            {
                return Ok(patientResponse);
            }
        }

        [HttpPut("{patientId:guid}/conditions/{conditionId:guid}")]
        public async Task<IActionResult> AddCondition(Guid patientId, Guid conditionId)
        {
            // Attempt to insert the condition (if it exists -> return 204)
            var conditionAdded = await pulsService.AddConditionToPatientAsync(
                patientId, conditionId
            );

            if (conditionAdded)
            {
                return NoContent();
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{patientId:guid}/conditions/{conditionId:guid}")]
        public async Task<IActionResult> DeleteCondition(Guid patientId, Guid conditionId)
        {
            var conditionRemoved = await pulsService.RemoveConditionFromPatientAsync(
                patientId, conditionId
            );

            if (conditionRemoved)
            {
                return NoContent();
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{patientId:guid}")]
        public async Task<IActionResult> DeletePatientById(Guid patientId)
        {
            var patientDeleted = await pulsService.DeletePatientByIdAsync(patientId);

            if (patientDeleted)
            {
                return NoContent();
            }
            else
            {
                return NotFound();
            }
        }
    }
}
