using ClinicManagement.DTOs.Clinics;
using FluentValidation;

namespace ClinicManagement.Validators.Clinics;

public class UpdateClinicDtoValidator : AbstractValidator<UpdateClinicDto>
{
    public UpdateClinicDtoValidator()
    {
        RuleFor(c => c.Name).NotEmpty().Length(3, 100);
        RuleFor(c => c.Speciality).NotEmpty().Length(3, 100);
        RuleFor(c => c.Location).NotEmpty().Length(3, 200);
        RuleFor(x => x.Phone).NotEmpty()
            .Matches(@"^(010|011|012|015)\d{8}$")
            .WithMessage("Phone number must be a valid Egyptian mobile number.");
    }
}