using System.Linq.Expressions;
using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces;

public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken token = default);
    Task<TEntity?> GetByIdAsync(int id, CancellationToken token = default);
    Task<int> AddAsync(TEntity entity, CancellationToken token = default);
    Task<int> UpdateAsync(TEntity entity, CancellationToken token = default);
    Task<int> DeleteAsync(TEntity entity, CancellationToken token = default);
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token = default);
}