namespace SavePoint.Domain.Entities;
public class GamePlanItem
{
    public int Id { get; set; }
    public int GamePlanId { get; set; }
    public GamePlan GamePlan { get; set; }
    public int GameId { get; set; }
    public Game Game { get; set; }
    public int Priority { get; set; }
}
