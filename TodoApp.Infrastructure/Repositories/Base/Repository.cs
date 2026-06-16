using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Repositories.Base;
using TodoApp.Domain.Shared.Entities;
using TodoApp.Infrastructure.Context;

namespace TodoApp.Infrastructure.Repositories.Base;

public class Repository<TEntity, TId> : IRepository<TEntity, TId> where TEntity :class, IEntity<TId>
{
    protected readonly AppDbContext _appDbContext;
    private readonly DbSet<TEntity> _dbSet;
    public Repository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
        _dbSet = _appDbContext.Set<TEntity>();
    }
    public async Task<bool> InsertAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        try
        {
            await _dbSet.AddAsync(entity, cancellationToken);
            await _appDbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while inserting the entity: {ex.Message}", ex);
        }
    }
    public async Task<List<TEntity>> GetAllAsync()
    {
        try
        {
            return await _dbSet.ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while retrieving entities: {ex.Message}", ex);
        }
    }
    public async Task<TEntity> GetByIdAsync(TId id)
    {
        try
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null)
            {
                throw new Exception($"Entity with id {id} not found.");
            }
            return entity;

        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while retrieving the entity: {ex.Message}", ex);
        }
    }    
    public async Task UpdateAsync(TEntity entity)
    {
        try
        {
            _dbSet.Update(entity);
            await _appDbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _appDbContext.Entry(entity).State = EntityState.Unchanged;
            throw new Exception($"An error occurred while updating the entity: {ex.Message}", ex);
        }
    }
    public async Task DeleteAsync(TId id)
    {
        try
        {
            var entity = _dbSet.Find(id) ?? throw new Exception($"Entity with id {id} not found.");
            _dbSet.Remove(entity);
            await _appDbContext.SaveChangesAsync();

        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while deleting the entity: {ex.Message}", ex);
        }
    }
}
