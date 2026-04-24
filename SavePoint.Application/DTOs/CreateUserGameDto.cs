using SavePoint.Domain.Enums;

namespace SavePoint.Application.DTOs;

public class CreateUserGameDto
{
    public int ExternalId { get; set; }
    public GameStatus Status { get; set; }
    public int? HoursPlayed { get; set; }
    public decimal? Rating { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }
    public List<string>? Tags { get; set; }
}