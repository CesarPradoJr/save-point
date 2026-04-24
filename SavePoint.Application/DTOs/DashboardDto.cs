using SavePoint.Domain.Enums;

namespace SavePoint.Application.DTOs;
public class DashboardDto
{
     public int TotalGames { get; set; }
    public int CompletedGames { get; set; }
    public int PlayingGames { get; set; }
    public int TotalHours { get; set; }
    public decimal AverageRating { get; set; }
    public List<RecentGameDto> RecentGames { get; set; } = new();
}
public class RecentGameDto
{
    public string GameName { get; set; } = string.Empty;
    public string? CoverUrl { get; set; }
    public GameStatus Status { get; set; }
    public decimal? Rating { get; set; }
}
