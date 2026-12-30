using ClinicManagement.Contexts;
using ClinicManagement.Exceptions;
using ClinicManagement.Profiles;
using ClinicManagement.Repositories.Classes;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Validators.Patients;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();

        // builder.Services.AddOpenApi();
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<ClinicDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
        builder.Services.AddAutoMapper(config => { config.AddProfile(new MappingProfile()); });
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();
        builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDtoValidator>();
        
        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        builder.Services.AddScoped<IClinicService, ClinicService>();
        builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
        builder.Services.AddScoped<IDoctorService, DoctorService>();
        builder.Services.AddScoped<IPatientService, PatientService>();
        builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        builder.Services.AddScoped<IAppointmentService, AppointmentService>();


        var app = builder.Build();

        await app.MigrateAndSeedAsync();
        // Configure the HTTP request pipeline.

        app.UseExceptionHandler();
        if (app.Environment.IsDevelopment())
        {
            // app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}