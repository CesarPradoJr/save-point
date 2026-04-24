namespace SavePoint.Application.DTOs;
public class CreateGameDto
{
    public int ExternalId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CoverUrl { get; set; }
    public DateTime? ReleaseDate { get; set; }
}
