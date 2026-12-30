using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class ClinicsController : ApiBaseController
    {
        private readonly IClinicService _clinicService;
        private readonly IValidator<CreateClinicDto> _createValidator;
        private readonly IValidator<UpdateClinicDto> _updateValidator;

        public ClinicsController(IClinicService clinicService, IValidator<CreateClinicDto> createValidator, IValidator<UpdateClinicDto> updateValidator)
        {
            _clinicService = clinicService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }
        
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken token)
        {
            var clinics = await _clinicService.GetAllClinicsAsync(token);
            return Ok(clinics);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id,  CancellationToken token)
        {
            var clinic = await _clinicService.GetClinicAsync(id, token);
            return clinic is null ? NotFound() : Ok(clinic);
        }
        
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken token)
        {
            var validationResult = await _createValidator.ValidateAsync(dto, token);
            if (!validationResult.IsValid) return ValidationProblem(ToModelState(validationResult));
            
            var clinic = await _clinicService.CreateClinicAsync(dto, token);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken token)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto, token);
            if (!validationResult.IsValid) return ValidationProblem(ToModelState(validationResult));
            
            var result = await _clinicService.UpdateClinicAsync(id, dto, token);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken token)
        {
            var result = await _clinicService.DeleteClinicAsync(id, token);
            return result ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(int id, ClinicStatusDto dto, CancellationToken token)
        {
            var result = await _clinicService.ChangeStatusAsync(id, dto, token);
            return result ? NoContent() : NotFound(); 
        }
        
    }
}
