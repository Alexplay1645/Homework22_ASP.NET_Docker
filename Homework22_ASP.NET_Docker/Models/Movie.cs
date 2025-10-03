namespace Homework22_ASP.NET_Docker.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int Votes { get; set; } = 0;
    }
}
