using Cinema.DataAccess;
using Cinema.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Cinema.Repositories
{
    public class Repository<T> :IRepository <T> where T : class
    {
        private ApplicationDbContext _context;
        private DbSet<T> _dbSet;
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
        {
            var entityCreated = await _dbSet.AddAsync(entity,cancellationToken);

            return entityCreated.Entity;
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }


        public async Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>>? expression =null, Expression<Func<T,object>>[]? include =null, CancellationToken cancellationToken = default, bool tracked = true) 
        {
            var entities = _dbSet.AsQueryable();
            if(expression is not null)
                entities = entities.Where(expression);

            if (!tracked)
                entities = entities.AsNoTracking();

            if(include is not null)
                foreach (var item in include)
                {
                    entities =entities.Include(item);
                }

                return await entities.ToListAsync(cancellationToken);
        }
        public async Task<T?> GetOne(Expression<Func<T, bool>>? expression, Expression<Func<T, object>>[]? include = null, CancellationToken cancellationToken = default,bool tracked = true)
        {
            return (await GetAsync(expression,include, cancellationToken)).FirstOrDefault();
        }

        public void Delete(T entity)
        {
                _context.Remove(entity);
            
        }
        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return 0;
            }
        }
       
    }
}
