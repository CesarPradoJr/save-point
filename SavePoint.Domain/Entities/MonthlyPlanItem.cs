using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Domain.Entities;
public class MonthlyPlanItem
{
    public int Id { get; set; }
    public int MonthlyPlanId { get; set; }
    public MonthlyPlan MonthlyPlan { get; set; } = null!;
    public int GameId { get; set; }
    public Game Game { get; set; } = null!;
}
