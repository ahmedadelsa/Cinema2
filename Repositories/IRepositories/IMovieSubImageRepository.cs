namespace Cinema.Repositories.IRepositories
{
    public interface IMovieSubImageRepository : IRepository<MovieSubImage>
    {
        void RemoveRange(IEnumerable<MovieSubImage> movies);
    }
}
