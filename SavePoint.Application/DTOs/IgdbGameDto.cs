namespace SavePoint.Application.DTOs;
public class IgdbGameDto
{
    public int ExternalId { get; set; }
    public string Name { get; set; }
    public string? CoverUrl { get; set; }
    public DateTime? ReleaseDate { get; set; }
}
