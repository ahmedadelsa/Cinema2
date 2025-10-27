namespace Cinema.Models
{
    public class Actor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public List<ActorMovie> ActorMovies { get; set; }
    }
}
