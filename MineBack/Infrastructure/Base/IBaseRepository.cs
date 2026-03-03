
using Domain.Base;
using Domain.Models.Groups;
using Infrastructure.Database;

namespace Infrastructure.Base
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<T> DeleteAsync(int id);
        IQueryable<T> Query();
    }
}
