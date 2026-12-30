namespace ClinicManagement.DTOs.Appointments;

public class AppointmentsQueryParameters
{
    public int? DoctorId { get; set; }
    public DateOnly? Date { get; set; }
}