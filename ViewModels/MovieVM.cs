namespace Cinema.ViewModels
{
    public class MovieVM
    {
        public Movie? Movie { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<CinemaName> CinemaNames { get; set; }
        public IEnumerable<MovieSubImage>? MovieSubImage { get; set; }
        public IEnumerable<Actor> Actors { get; set; }
    }
}
