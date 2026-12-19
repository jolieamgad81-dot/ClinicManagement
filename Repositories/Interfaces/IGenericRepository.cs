using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);

        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);

        /// <summary>Adds the entity and saves. Returns the number of affected rows.</summary>
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);

        /// <summary>Updates the entity and saves. Returns the number of affected rows.</summary>
        Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default);

        /// <summary>Deletes the entity and saves. Returns the number of affected rows.</summary>
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
    }
}
