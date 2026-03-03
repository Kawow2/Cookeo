using Domain.Base;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Base
{
    public class DbService(MineDbContext context) : IDbService
    {

        public IQueryable<T> Query<T>() where T : BaseEntity
        {
            return context.Set<T>().AsQueryable();
        }

        public async Task<T> AddAsync<T>(T entity) where T : BaseEntity
        {
            ArgumentNullException.ThrowIfNull(entity);

            await context.Set<T>().AddAsync(entity);
            await context.SaveChangesAsync();
            return entity;
        }

        public async Task<int> RemoveAsync<T>(int id) where T : BaseEntity
        {
            var entity = await context.Set<T>().FindAsync(id);
            ArgumentNullException.ThrowIfNull(entity);

            context.Set<T>().Remove(entity);
            await context.SaveChangesAsync();
            return id;
        }

        public async Task UpdateAsync<T>(T entity) where T : BaseEntity
        {
            ArgumentNullException.ThrowIfNull(entity);

            context.Entry(entity).State = EntityState.Modified;
            await context.SaveChangesAsync();
        }

        public async Task UpdateRangeAsync<T>(List<T> entities) where T : BaseEntity
        {
            ArgumentNullException.ThrowIfNull(entities);
            context.Set<T>().UpdateRange(entities);
            await context.SaveChangesAsync();
        }

        public async Task AddRangeAsync<T>(List<T> entities) where T : BaseEntity
        {
            ArgumentNullException.ThrowIfNull(entities);
            context.Set<T>().AddRange(entities);
            await context.SaveChangesAsync();

        }

        public async Task RemoveRangeAsync<T>(List<T> entities) where T : BaseEntity
        {
            ArgumentNullException.ThrowIfNull(entities);
            context.Set<T>().RemoveRange(entities);
            await context.SaveChangesAsync();
        }
    }
}
