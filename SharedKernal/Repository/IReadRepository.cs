using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SharedKernel.Repositories
{
    public interface IReadRepository<T,ID> where T : BaseEntity<ID>
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> ListAsync(Expression<Func<T, bool>>? filter = null);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync(Expression<Func<T, bool>>? filter = null);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>>? filter = null);
    }

}