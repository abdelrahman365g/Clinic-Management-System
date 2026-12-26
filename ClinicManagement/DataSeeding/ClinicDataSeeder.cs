using System.Text.Json;
using System.Text.Json.Serialization;
using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.DataSeeding;

public static class ClinicDataSeeder
{
    public static async Task SeedData(ClinicDbContext context, string filePath, ILogger logger,
        CancellationToken cancellationToken = default)
    {
        if (!await context.Clinics.AnyAsync(cancellationToken))
        {
            var clinics = LoadFromJson<Clinic>(filePath, "clinics.json");
            await context.Clinics.AddRangeAsync(clinics, cancellationToken);
            logger.LogInformation($"Seeded {clinics.Count} clinics data.");
        }
        
        if (!await context.Doctors.AnyAsync(cancellationToken))
        {
            var doctors = LoadFromJson<Doctor>(filePath, "doctors.json");
            await context.Doctors.AddRangeAsync(doctors, cancellationToken);
            logger.LogInformation($"Seeded {doctors.Count} doctors data.");
        }
        
        if (!await context.Patients.AnyAsync(cancellationToken))
        {
            var patients = LoadFromJson<Patient>(filePath, "patients.json");
            await context.Patients.AddRangeAsync(patients, cancellationToken);
            logger.LogInformation($"Seeded {patients.Count} patients data.");
        }

        if (context.ChangeTracker.HasChanges()) await context.SaveChangesAsync(cancellationToken);
    }

    private static List<T> LoadFromJson<T>(string dirPath, string fileName)
    {
        var filePath = Path.Combine(dirPath, fileName);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter());
        var jsonData = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<T>>(jsonData, options) ?? [];
    }
}