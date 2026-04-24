namespace SavePoint.Domain.Entities;
public class GamePlan
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public ICollection<GamePlanItem> Games { get; set; } = new List<GamePlanItem>();
}

