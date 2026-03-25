using Microsoft.EntityFrameworkCore;
using Practica3.Domain.Core;
using Practica3.Domain.Repository;
using Practica3.Infrastructure.Context;

namespace Practica3.Infrastructure.Core;

public abstract class BaseRepository<TDomain, TModel> : IRepository<TDomain>
    where TDomain : BaseEntity
    where TModel : class
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<TModel> DbSet;

    protected BaseRepository(AppDbContext context)
    {
        Context = context;
        DbSet = context.Set<TModel>();
    }

    protected abstract TDomain ToDomain(TModel model);
    protected abstract TModel ToModel(TDomain entity);

    public virtual async Task<IEnumerable<TDomain>> GetAllAsync()
    {
        var models = await DbSet.ToListAsync();
        return models.Select(ToDomain);
    }

    public virtual async Task<TDomain?> GetByIdAsync(int id)
    {
        var model = await DbSet.FindAsync(id);
        return model is null ? null : ToDomain(model);
    }

    public virtual async Task<TDomain> AddAsync(TDomain entity)
    {
        var model = ToModel(entity);
        await DbSet.AddAsync(model);
        await Context.SaveChangesAsync();
        return ToDomain(model);
    }

    public abstract Task<TDomain?> UpdateAsync(int id, TDomain entity);

    public virtual async Task<bool> DeleteAsync(int id)
    {
        var model = await DbSet.FindAsync(id);

        if (model is null)
        {
            return false;
        }

        DbSet.Remove(model);
        await Context.SaveChangesAsync();
        return true;
    }
}
