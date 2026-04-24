using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Application.DTOs;
public class MonthlyPlanItemResponseDto
{
    public int Id { get; set; }
    public GameResponseDto Game { get; set; } = null!;
}
