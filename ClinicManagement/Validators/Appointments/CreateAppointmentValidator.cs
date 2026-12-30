using ClinicManagement.DTOs.Appointments;
using FluentValidation;

namespace ClinicManagement.Validators.Appointments;

public class CreateAppointmentValidator : AbstractValidator<CreateAppointmentDto>
{
    private static readonly int[] AllowedDurations = [15, 30, 45, 60];

    public CreateAppointmentValidator()
    {
        RuleFor(x => x.PatientId).GreaterThan(0);
        RuleFor(x => x.DoctorId).GreaterThan(0);

        RuleFor(x => x.StartTime).GreaterThan(DateTime.Now).WithMessage("Start time must be in the future.");
        
        RuleFor(x => x.DurationMinutes).Must(duration => AllowedDurations.Contains(duration))
            .WithMessage($"Duration must be one of the following values: {string.Join(", ", AllowedDurations)}.");
    }
}