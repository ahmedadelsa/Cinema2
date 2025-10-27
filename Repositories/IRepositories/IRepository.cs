using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Cinema.Repositories.IRepositories
{
    public interface IRepository<T> where T : class
    {
        Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default);
        void Update(T entity);
        Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>>? expression = null, Expression<Func<T, object>>[]? include = null, CancellationToken cancellationToken = default, bool tracked = true);
        Task<T?> GetOne(Expression<Func<T, bool>>? expression, Expression<Func<T, object>>[]? include = null, CancellationToken cancellationToken = default, bool tracked = true);
        void Delete(T entity);
        Task<int> CommitAsync(CancellationToken cancellationToken = default);
        
    }
}
