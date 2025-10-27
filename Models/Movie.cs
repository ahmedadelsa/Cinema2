namespace Cinema.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public DateTime ShowTime { get; set; }
        public bool Status { get; set; }
        public string MainImg { get; set; }
        public List<MovieSubImage> MovieSubImgs { get; set; }
        public List<ActorMovie> ActorMovies { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int CinemaId { get; set; }
        public CinemaName Cinema { get; set; }
    }
}
