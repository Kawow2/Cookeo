using Domain.Base;

namespace Infrastructure.Base
{
    public interface IDbService
    {
        IQueryable<T> Query<T>() where T : BaseEntity;
        Task<T> AddAsync<T>(T entity) where T : BaseEntity;
        Task<int> RemoveAsync<T>(int id) where T : BaseEntity;
        Task UpdateAsync<T>(T entity) where T : BaseEntity;
        Task UpdateRangeAsync<T>(List<T> entities) where T : BaseEntity;
        Task AddRangeAsync<T>(List<T> entities) where T : BaseEntity;
        Task RemoveRangeAsync<T>(List<T> entities) where T : BaseEntity;

    }
}
