namespace Cinema.Models
{
    public class CinemaName
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
