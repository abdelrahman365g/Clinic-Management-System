using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(StatusCodes.Status500InternalServerError,  Type = typeof(ProblemDetails))]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;
        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }
        
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken token)
        {
            var patients = await _patientService.GetAllPatients(token);
            return Ok(patients);
        }
        
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken token)
        {
            var patient = await _patientService.GetPatientById(id, token);
            if (patient == null)
            {
                return NotFound();
            }
            return Ok(patient);
        }
        
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<PatientDto>> Create([FromBody] CreatePatientDto dto, CancellationToken token)
        {
            var createdPatient = await _patientService.CreatePatient(dto, token);
            return CreatedAtAction(nameof(GetById), new { id = createdPatient.Id }, createdPatient);
        }
        
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientDto dto, CancellationToken token)
        {
            var result = await _patientService.UpdatePatient(id, dto, token);
            return result ? NoContent() : NotFound();
        }
        
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken token)
        {
            var result = await _patientService.DeletePatient(id, token);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        
    }
}
