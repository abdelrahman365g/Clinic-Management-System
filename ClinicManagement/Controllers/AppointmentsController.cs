using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers;

public class AppointmentsController : ApiBaseController
{
    private readonly IAppointmentService _appointmentService;
    private readonly IValidator<CreateAppointmentDto> _createAppointmentValidator;

    public AppointmentsController(IAppointmentService appointmentService, IValidator<CreateAppointmentDto> createAppointmentValidator)
    {
        _appointmentService = appointmentService;
        _createAppointmentValidator = createAppointmentValidator;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AppointmentDto>>> GetAllAppointments([FromQuery] AppointmentsQueryParameters queryParameters, CancellationToken token)
    {
        var appointments = await _appointmentService.SearchAsync(queryParameters, token);
        return Ok(appointments);
    }
    
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AppointmentDto>> GetAppointmentById(int id, CancellationToken token)
    {
        var appointment = await _appointmentService.GetByIdAsync(id, token);
        return appointment is null ? NotFound() : Ok(appointment);
    }
    
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AppointmentDto>> CreateAppointment([FromBody] CreateAppointmentDto dto, CancellationToken token)
    {
        var validationResult = await _createAppointmentValidator.ValidateAsync(dto, token);
        if (!validationResult.IsValid)
            return ValidationProblem(ToModelState(validationResult));
        
        var createdAppointment = await _appointmentService.CreateAsync(dto, token);
        return CreatedAtAction(nameof(GetAppointmentById), new { id = createdAppointment.Id }, createdAppointment);
    }
    
    [HttpPost("{id}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> CancelAppointment(int id, CancellationToken token)
    {
        var result = await _appointmentService.CancelAsync(id, token);
        return result ? NoContent() : NotFound();
    }
}