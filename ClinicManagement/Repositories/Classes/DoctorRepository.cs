using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes;

public class DoctorRepository:GenericRepository<Doctor>, IDoctorRepository
{
    public DoctorRepository(ClinicDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken token = default)
    {
        return await _dbSet.AsNoTracking().Include(d => d.Clinic)
            .ToListAsync(token);
    }

    public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken token = default)
    {
        return await _dbSet.AsNoTracking().Include(d => d.Clinic)
            .FirstOrDefaultAsync(d => d.Id == id, token);
    }
}