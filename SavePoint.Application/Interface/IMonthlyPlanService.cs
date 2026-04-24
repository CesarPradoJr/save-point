using SavePoint.Application.DTOs;
using SavePoint.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Application.Interface;
public interface IMonthlyPlanService
{
    Task<MonthlyPlan> CreateAsync(int userId, CreateMonthlyPlanDto dto);
    Task AddGameAsync(int userId, AddGameToPlanDto dto);
    Task<List<MonthlyPlanResponseDto>> GetAllAsync(int userId);

}
