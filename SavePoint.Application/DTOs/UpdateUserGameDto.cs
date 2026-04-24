using SavePoint.Domain.Enums;

public class UpdateUserGameDto
{
    public GameStatus? Status { get; set; }

    public int? HoursPlayed { get; set; }

    public decimal? Rating { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Notes { get; set; }

    public List<string>? Tags { get; set; }
}