namespace SavePoint.Domain.Entities;
public class Game
{
    public int Id { get; set; }
    public int ExternalID { get; set; }
    public string Name { get; set; }
    public string? CoverUrl { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public ICollection<UserGame> UserGames { get; set; } = new List<UserGame>();
}
