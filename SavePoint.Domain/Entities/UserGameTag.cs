namespace SavePoint.Domain.Entities;

public class UserGameTag
{
    public int UserGameId { get; set; }
    public UserGame UserGame { get; set; }
    public int TagId { get; set; }
    public Tag Tag { get; set; }
}