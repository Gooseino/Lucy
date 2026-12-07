using System.Linq.Expressions;
using API1.Models;
using Microsoft.EntityFrameworkCore;

namespace API1.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly VsropClothingContext Context;
        protected readonly DbSet<T> Set;
        private readonly string _keyName;

        public Repository(VsropClothingContext context)
        {
            Context = context;
            Set = context.Set<T>();
            _keyName = context.Model.FindEntityType(typeof(T))!.FindPrimaryKey()!.Properties[0].Name;
        }

        protected virtual IQueryable<T> Query() => Set;

        public async Task<(List<T> Items, int TotalCount)> GetPageAsync(int page, int pageSize, Expression<Func<T, bool>>? filter = null)
        {
            var totalCount = filter is null ? await Set.CountAsync() : await Set.CountAsync(filter);
            var query = filter is null ? Query() : Query().Where(filter);
            var items = await query
                .OrderBy(e => EF.Property<int>(e, _keyName))
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public Task<T?> GetByIdAsync(int id) =>
            Query().FirstOrDefaultAsync(e => EF.Property<int>(e, _keyName) == id);

        public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate) =>
            Query().FirstOrDefaultAsync(predicate);

        public Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate) => Set.AnyAsync(predicate);

        public void Add(T entity) => Set.Add(entity);

        public void Remove(T entity) => Set.Remove(entity);

        public void RemoveRange(IEnumerable<T> entities) => Set.RemoveRange(entities);

        public Task SaveChangesAsync() => Context.SaveChangesAsync();
    }
}
