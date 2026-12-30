using ClinicManagement.DTOs.Appointments;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class PatientsController : ApiBaseController
    {
        private readonly IPatientService _patientService;
        private readonly IValidator<CreatePatientDto> _validator;
        private readonly IValidator<UpdatePatientDto> _updateValidator;
        private readonly IAppointmentService _appointmentService;

        public PatientsController(IPatientService patientService, IAppointmentService appointmentService,
            IValidator<CreatePatientDto> validator, IValidator<UpdatePatientDto> updateValidator)
        {
            _patientService = patientService;
            _appointmentService = appointmentService;
            _validator = validator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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
            var result = await _validator.ValidateAsync(dto, token);
            if (!result.IsValid) return ValidationProblem(ToModelState(result));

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
            var validationResult = await _updateValidator.ValidateAsync(dto, token);
            if (!validationResult.IsValid) return ValidationProblem(ToModelState(validationResult));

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
        
        [HttpGet("{id:int}/appointments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetPatientAppointments(int id, [FromQuery] DateOnly? startTime, [FromQuery] DateOnly? endTime, CancellationToken token)
        {
            var patient = await _patientService.GetPatientById(id, token);
            if (patient == null)
            {
                return NotFound();
            }

            var appointments = await _appointmentService.GetPatientHistoryAsync(id, startTime, endTime, token);
            return Ok(appointments);
        }
    }
}