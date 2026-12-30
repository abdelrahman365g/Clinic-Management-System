using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class DoctorsController : ApiBaseController
    {
        private readonly IDoctorService _doctorService;
        private readonly IValidator<CreateDoctorDto> _createValidator;
        private readonly IValidator<UpdateDoctorDto> _updateValidator;

        public DoctorsController(IDoctorService doctorService, IValidator<CreateDoctorDto> createValidator,
            IValidator<UpdateDoctorDto> updateValidator)
        {
            _doctorService = doctorService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken token)
        {
            var doctors = await _doctorService.GetAllDoctorsAsync(token);
            return Ok(doctors);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto?>> GetById(int id, CancellationToken token)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id, token);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken token)
        {
            var validationResult = await _createValidator.ValidateAsync(dto, token);
            if (!validationResult.IsValid) return ValidationProblem(ToModelState(validationResult));

            var doctor = await _doctorService.CreateDoctorAsync(dto, token);
            if (doctor is null) return BadRequest($"Clinic {dto.ClinicId} does not exist.");

            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken token)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto, token);
            if (!validationResult.IsValid) return ValidationProblem(ToModelState(validationResult));

            var result = await _doctorService.UpdateDoctorAsync(id, dto, token);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken token)
        {
            var result = await _doctorService.DeleteDoctorAsync(id, token);
            return result ? NoContent() : NotFound();
        }
    }
}