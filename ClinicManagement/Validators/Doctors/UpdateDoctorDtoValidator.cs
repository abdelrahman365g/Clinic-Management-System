using ClinicManagement.DTOs.Doctors;
using FluentValidation;

namespace ClinicManagement.Validators.Doctors;

public class UpdateDoctorDtoValidator : AbstractValidator<UpdateDoctorDto>
{
    public UpdateDoctorDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().Length(3, 100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().Length(5, 100);
        RuleFor(x => x.Phone).NotEmpty()
            .Matches(@"^(010|011|012|015)\d{8}$")
            .WithMessage("Phone number must be a valid Egyptian mobile number.");
        RuleFor(x => x.Title).IsInEnum();
        RuleFor(x => x.YearsOfExperience).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ClinicId).NotEmpty().GreaterThan(0);
    }
}