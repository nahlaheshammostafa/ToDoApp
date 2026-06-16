using TodoApp.Domain.Shared.Entities;

namespace TodoApp.Domain.Repositories.Base
{
    public interface IRepository<TEntity, TId> where TEntity :  IEntity<TId>
    {
        Task<TEntity> GetByIdAsync(TId id);
        Task<List<TEntity>> GetAllAsync();
        Task<bool> InsertAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(TEntity entity);
        Task DeleteAsync(TId id);
    }
}
