using ClinicManagement.DTOs.Patients;
using FluentValidation;

namespace ClinicManagement.Validators.Patients;

public class UpdatePatientDtoValidator:AbstractValidator<UpdatePatientDto>
{
    public UpdatePatientDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().Length(3, 100);

        RuleFor(x => x.Phone).NotEmpty()
            .Matches(@"^(010|011|012|015)\d{8}$")
            .WithMessage("Phone number must be a valid Egyptian mobile number.");

        RuleFor(x => x.Email).MaximumLength(100)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.DateOfBirth).LessThan(DateOnly.FromDateTime(DateTime.Now))
            .WithMessage("Date of birth must be in the past.");

        RuleFor(x => x.Gender).IsInEnum();
    }
    
}