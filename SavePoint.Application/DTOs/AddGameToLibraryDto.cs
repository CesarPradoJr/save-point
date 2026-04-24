using SavePoint.Domain.Enums;

public class AddGameToLibraryDto
{
    // Dados do Game (global)
    public int ExternalId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CoverUrl { get; set; }
    public DateTime? ReleaseDate { get; set; }

    // Dados do usuário
    public GameStatus Status { get; set; }
    public int? HoursPlayed { get; set; }
    public decimal? Rating { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }
    public List<string>? Tags { get; set; }
}