namespace SavePoint.Domain.Entities;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<UserGameTag> UserGameTags { get; set; } = new List<UserGameTag>();
}