using Microsoft.EntityFrameworkCore;
using SavePoint.Application.DTOs;
using SavePoint.Application.Interface;
using SavePoint.Domain.Entities;
using SavePoint.Infrastructure.Data;

namespace SavePoint.Application.Services;

public class MonthlyPlanService : IMonthlyPlanService
{
    private readonly SavePointDbContext _context;
    private readonly IIgdbService _igdbService;

    public MonthlyPlanService(SavePointDbContext context, IIgdbService igdbService)
    {
        _context = context;
        _igdbService = igdbService;
    }

    public async Task<MonthlyPlan> CreateAsync(int userId, CreateMonthlyPlanDto dto)
    {
        var existing = await _context.MonthlyPlans
            .FirstOrDefaultAsync(p =>
                p.Year == dto.Year &&
                p.Month == dto.Month &&
                p.UserId == userId);

        if (existing != null)
            return existing;

        var plan = new MonthlyPlan
        {
            Year = dto.Year,
            Month = dto.Month,
            UserId = userId
        };

        _context.MonthlyPlans.Add(plan);
        await _context.SaveChangesAsync();

        return plan;
    }

    public async Task AddGameAsync(int userId, AddGameToPlanDto dto)
    {
        // Pega o plano já validando usuário (melhor que AnyAsync)
        var plan = await _context.MonthlyPlans
            .FirstOrDefaultAsync(p => p.Id == dto.PlanId && p.UserId == userId);

        if (plan == null)
            throw new Exception("Plano mensal não encontrado ou não pertence ao usuário");

        // Verifica jogo
        var game = await _context.Games
            .FirstOrDefaultAsync(g => g.ExternalID == dto.ExternalId);

        if (game == null)
        {
            var rawgGame = await _igdbService.GetByIdAsync(dto.ExternalId);

            if (rawgGame == null)
                throw new Exception("Game não encontrado na RAWG");

            game = new Game
            {
                ExternalID = rawgGame.ExternalId,
                Name = rawgGame.Name,
                CoverUrl = rawgGame.CoverUrl,
                ReleaseDate = rawgGame.ReleaseDate.HasValue
                    ? DateTime.SpecifyKind(rawgGame.ReleaseDate.Value, DateTimeKind.Utc)
                    : null,
            };
            _context.Games.Add(game);
            await _context.SaveChangesAsync();
        }

        // Evita duplicidade
        var exists = await _context.MonthlyPlanItems
            .AnyAsync(i => i.MonthlyPlanId == dto.PlanId && i.GameId == game.Id);

        if (exists)
            throw new Exception("Jogo já está na biblioteca");

        var item = new MonthlyPlanItem
        {
            MonthlyPlanId = dto.PlanId,
            GameId = game.Id
        };

        _context.MonthlyPlanItems.Add(item);
        await _context.SaveChangesAsync();
    }



    public async Task<List<MonthlyPlanResponseDto>> GetAllAsync(int userId)
    {
        var plans = await _context.MonthlyPlans
            .Where(x => x.UserId == userId)
            .Include(p => p.Items)
            .ThenInclude(i => i.Game)
            .OrderByDescending(p => p.Year)
            .ThenByDescending(p => p.Month)
            .ToListAsync();

        return plans.Select(p => new MonthlyPlanResponseDto
        {
            Id = p.Id,
            Year = p.Year,
            Month = p.Month,
            Items = p.Items.Select(i => new MonthlyPlanItemResponseDto
            {
                Id = i.Id,
                Game = new GameResponseDto
                {
                    Id = i.Game.Id,
                    Name = i.Game.Name,
                    CoverUrl = i.Game.CoverUrl
                }
            }).ToList()
        }).ToList();
    }
}
