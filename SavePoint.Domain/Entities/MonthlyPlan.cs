using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Domain.Entities;
public class MonthlyPlan
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Month {  get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public List<MonthlyPlanItem> Items { get; set; } = new();
}
