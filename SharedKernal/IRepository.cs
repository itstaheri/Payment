using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SharedKernel.Repositories
{
    public interface IRepository<T,ID> where T : BaseEntity<ID>
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<T?> GetByIdAsync(object id);

        Task<IEnumerable<T>> ListAsync();
        Task<IEnumerable<T>> ListAsync(Expression<Func<T, bool>>? filter = null);

        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);

        void Update(T entity);
        void UpdateRange(IEnumerable<T> entities);

        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);

        Task<int> CountAsync(Expression<Func<T, bool>>? filter = null);

        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>>? filter = null);

        Task<IEnumerable<T>> GetPagedAsync<TKey>(
            int pageIndex,
            int pageSize,
            Expression<Func<T, bool>>? filter = null,
            Expression<Func<T, TKey>>? orderBy = null,
            bool ascending = true,
            params Expression<Func<T, object>>[] includes
        );

        Task<int> SaveChangesAsync();
    }
}