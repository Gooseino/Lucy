using System.Linq.Expressions;

namespace API1.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<(List<T> Items, int TotalCount)> GetPageAsync(int page, int pageSize, Expression<Func<T, bool>>? filter = null);

        Task<T?> GetByIdAsync(int id);

        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

        void Add(T entity);

        void Remove(T entity);

        void RemoveRange(IEnumerable<T> entities);

        Task SaveChangesAsync();
    }
}
