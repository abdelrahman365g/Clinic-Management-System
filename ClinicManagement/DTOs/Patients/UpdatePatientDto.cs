using System.ComponentModel.DataAnnotations;
using ClinicManagement.Entities.Enums;

namespace ClinicManagement.DTOs.Patients;

public class UpdatePatientDto
{
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? Email { get; set; }
    public DateOnly DateOfBirth { get; set; }
    [EnumDataType(typeof(Gender))]
    public Gender Gender { get; set; }
}