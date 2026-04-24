using Microsoft.EntityFrameworkCore;
using SavePoint.Application.DTOs;
using SavePoint.Application.Interface;
using SavePoint.Domain.Entities;
using SavePoint.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Application.Services;
public class GameService : IGameService
{
    private readonly SavePointDbContext _context;

    public GameService(SavePointDbContext context)
    {
        _context = context;
    }

    public async Task<Game> CreateAsync(CreateGameDto dto)
    {
        var existingGame = await _context.Games
            .FirstOrDefaultAsync(g => g.ExternalID == dto.ExternalId);

        if (existingGame != null)
        {
            return existingGame;
        }

        var game = new Game
        {
            ExternalID = dto.ExternalId,
            Name = dto.Name,
            CoverUrl = dto.CoverUrl,
            ReleaseDate = dto.ReleaseDate
        };

        _context.Games.Add(game);
        await _context.SaveChangesAsync();

        return game;
    }

    public async Task<List<Game>> GetAllAsync()
    {
        return await _context.Games.ToListAsync();
    }
}
