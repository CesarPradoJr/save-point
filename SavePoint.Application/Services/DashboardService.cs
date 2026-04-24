using Microsoft.EntityFrameworkCore;
using SavePoint.Application.DTOs;
using SavePoint.Application.Interface;
using SavePoint.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Application.Services;
public class DashboardService : IDashboardService
{
    private readonly SavePointDbContext _context;
    
    public DashboardService(SavePointDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetAsync(int userId)
    {
        var userGames = await _context.UserGames
            .Where(ug => ug.UserId == userId)
            .Include(ug => ug.Game)
            .ToListAsync();

        var dto = new DashboardDto
        {
            TotalGames = userGames.Count,
            CompletedGames = userGames.Count(ug => ug.Status == Domain.Enums.GameStatus.Completed),
            PlayingGames = userGames.Count(ug => ug.Status == Domain.Enums.GameStatus.Playing),

            TotalHours = userGames.Sum(ug => ug.HoursPlayed ?? 0),

            AverageRating = userGames
                .Where(ug => ug.Rating.HasValue)
                .Average(ug => ug.Rating) ?? 0,

            RecentGames = userGames
                .OrderByDescending(ug => ug.Id)
                .Take(5)
                .Select(ug => new RecentGameDto
                {
                    GameName = ug.Game.Name,
                    CoverUrl = ug.Game.CoverUrl,
                    Status = ug.Status
                })
                .ToList()
        };

        return dto;
    }
}
