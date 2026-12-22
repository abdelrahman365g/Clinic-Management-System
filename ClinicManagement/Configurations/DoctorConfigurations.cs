using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Configurations;

public class DoctorConfigurations:IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.Property(d => d.FullName).IsRequired().HasMaxLength(100);
        
        builder.Property(d => d.Email).IsRequired().HasMaxLength(100);
        builder.HasIndex(d => d.Email).IsUnique();
        
        builder.Property(d => d.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.HasIndex(d => d.PhoneNumber).IsUnique();
        
        builder.Property(d => d.Title).HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.CreatedAt).HasDefaultValueSql("GETDATE()");
        
        builder.HasOne(d => d.Clinic)
            .WithMany(c => c.Doctors)
            .HasForeignKey(d => d.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}