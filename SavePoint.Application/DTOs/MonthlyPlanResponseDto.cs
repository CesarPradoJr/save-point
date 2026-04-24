using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Application.DTOs;
public class MonthlyPlanResponseDto
{
    public int Id { get; set; }
    public int  Year { get; set; }
    public int Month {  get; set; }
    public List<MonthlyPlanItemResponseDto> Items { get; set; } = new();
}
