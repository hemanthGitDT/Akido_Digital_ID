using EnterpriseGatewayPortal.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Persistance.Repositories
{
    public class GenericRepository<TEntity, TContext> : IGenericRepository<TEntity>
        where TEntity : class
        where TContext : DbContext
    {
        protected readonly TContext Context;
        protected readonly ILogger Logger;
        public GenericRepository(TContext context,
            ILogger logger)
        {
            this.Context = context;
            this.Logger = logger;
        }

        public async Task<TEntity> GetByIdAsync(int id)
        {
            try
            {
                return await Context.Set<TEntity>().FindAsync(id);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetByIdAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public TEntity GetById(int id)
        {
            try
            {
                return Context.Set<TEntity>().Find(id);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetById:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            try
            {
                return await Context.Set<TEntity>().AsNoTracking().ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task AddAsync(TEntity model)
        {
            try
            {
                await Context.Set<TEntity>().AddAsync(model);
            }
            catch (Exception error)
            {
                string errorMessage = $"AddAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }

        public void Add(TEntity model)
        {
            try
            {
                Context.Set<TEntity>().Add(model);
            }
            catch (Exception error)
            {
                string errorMessage = $"Add:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }

        public void Update(TEntity model)
        {
            try
            {
                Context.Set<TEntity>().Update(model);
            }
            catch (Exception error)
            {
                string errorMessage = $"Update:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }

        public void Reload(TEntity model)
        {
            try
            {
                Context.Entry(model).Reload();
            }
            catch (Exception error)
            {
                string errorMessage = $"Reload:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }
        public void Remove(TEntity model)
        {
            try
            {
                Context.Set<TEntity>().Remove(model);
            }
            catch (Exception error)
            {
                string errorMessage = $"Remove:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }
    }
}
