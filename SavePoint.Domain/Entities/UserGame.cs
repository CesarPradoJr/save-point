using SavePoint.Domain.Enums;

namespace SavePoint.Domain.Entities;
public class UserGame
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public Game Game { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public GameStatus Status { get; set; }
    public int? HoursPlayed { get; set; }
    public decimal? Rating { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public ICollection<PlaySession> Sessions { get; set; } = new List<PlaySession>();
    public ICollection<UserGameTag> UserGameTags { get; set; } = new List<UserGameTag>();
}
