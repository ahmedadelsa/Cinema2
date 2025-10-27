using Cinema.DataAccess;
using Cinema.Repositories.IRepositories;

namespace Cinema.Repositories
{
    public class MovieSubImageRepository  : Repository<MovieSubImage>, IMovieSubImageRepository
    {
        private ApplicationDbContext _context = new();
        public MovieSubImageRepository(ApplicationDbContext context) : base(context) 
        {
            _context = context;
        }
        public void RemoveRange(IEnumerable<MovieSubImage> movies)
        {
            _context.RemoveRange(movies);
        }
    }
}
