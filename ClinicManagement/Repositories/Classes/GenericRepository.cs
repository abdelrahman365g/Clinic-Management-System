using System.Linq.Expressions;
using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes;

public class GenericRepository<TEntity>: IGenericRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly ClinicDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public GenericRepository(ClinicDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<TEntity>();
    }
    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken token = default)
    {
        return await _dbSet.AsNoTracking().ToListAsync(token);
    }

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken token = default)
    {
        return await _dbSet.FindAsync([id], token);
    }

    public async Task<int> AddAsync(TEntity entity, CancellationToken token = default)
    {
        _dbSet.Add(entity);
        return await _context.SaveChangesAsync(token);
    }

    public async Task<int> UpdateAsync(TEntity entity, CancellationToken token = default)
    {
        _dbSet.Update(entity);
        return await _context.SaveChangesAsync(token);
    }

    public async Task<int> DeleteAsync(TEntity entity, CancellationToken token = default)
    {
        _dbSet.Remove(entity);
        return await _context.SaveChangesAsync(token);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token = default)
    {
        return await _dbSet.AnyAsync(predicate, token);
    }
}