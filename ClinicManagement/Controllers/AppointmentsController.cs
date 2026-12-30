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
    public async Task<ActionResult<List<AppointmentDto>>> GetAllAppointments([FromQuery] AppointmentsQueryParameters queryParameters, CancellationToken token)
    {
        var appointments = await _appointmentService.SearchAsync(queryParameters, token);
        return Ok(appointments);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<AppointmentDto>> GetAppointmentById(int id, CancellationToken token)
    {
        var appointment = await _appointmentService.GetByIdAsync(id, token);
        return appointment is null ? NotFound() : Ok(appointment);
    }
    
    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> CreateAppointment([FromBody] CreateAppointmentDto dto, CancellationToken token)
    {
        var validationResult = await _createAppointmentValidator.ValidateAsync(dto, token);
        if (!validationResult.IsValid)
            return ValidationProblem(ToModelState(validationResult));
        
        var createdAppointment = await _appointmentService.CreateAsync(dto, token);
        return CreatedAtAction(nameof(GetAppointmentById), new { id = createdAppointment.Id }, createdAppointment);
    }
    
    [HttpPost("{id}/cancel")]
    public async Task<ActionResult> CancelAppointment(int id, CancellationToken token)
    {
        var result = await _appointmentService.CancelAsync(id, token);
        return result ? NoContent() : NotFound();
    }
}