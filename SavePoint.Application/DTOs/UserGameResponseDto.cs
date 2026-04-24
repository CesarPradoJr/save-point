using SavePoint.Domain.Enums;

namespace SavePoint.Application.DTOs;

public class UserGameResponseDto 
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public string GameName { get; set; } = string.Empty;
    public string? CoverUrl { get; set; }
    public GameStatus Status { get; set; }
    public int? HoursPlayed { get; set; }
    public decimal? Rating { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }
    public List<string>? Tags { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}