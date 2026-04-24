using Microsoft.EntityFrameworkCore;
using SavePoint.Application.Interface;
using SavePoint.Domain.Entities;
using SavePoint.Domain.Enums;
using SavePoint.Infrastructure.Data;

namespace SavePoint.Application.Services;
public class LibraryService : ILibraryService
{
    private readonly SavePointDbContext _context;

    public LibraryService(SavePointDbContext context)
    {
        _context = context;
    }

    public async Task AddGameAsync(int userId, AddGameToLibraryDto dto)
    {
        // 🔎 Validações
        if (dto.Rating.HasValue)
        {
            if (dto.Rating < 0.5m || dto.Rating > 5m)
                throw new Exception("Rating deve ser entre 0.5 e 5");

            if (dto.Rating % 0.5m != 0)
                throw new Exception("Rating deve ser múltiplo de 0.5");
        }

        if (dto.StartDate.HasValue && dto.EndDate.HasValue && dto.EndDate < dto.StartDate)
            throw new Exception("Data inválida");

        // 🧠 Regra de negócio
        if (dto.Status == GameStatus.Completed && dto.EndDate == null)
            dto.EndDate = DateTime.UtcNow;

        // 1. Buscar ou criar Game
        var game = await _context.Games
            .FirstOrDefaultAsync(g => g.ExternalID == dto.ExternalId);

        if (game == null)
        {
            game = new Game
            {
                ExternalID = dto.ExternalId,
                Name = dto.Name,
                CoverUrl = dto.CoverUrl,
                ReleaseDate = dto.ReleaseDate
            };

            _context.Games.Add(game);
        }

        // 2. Verificar duplicidade (CORRIGIDO)
        var exists = await _context.UserGames
            .AnyAsync(ug => ug.GameId == game.Id && ug.UserId == userId);

        if (exists)
            return;

        // 3. Criar UserGame
        var userGame = new UserGame
        {
            UserId = userId,
            Game = game, // 👈 melhor que usar GameId aqui

            Status = dto.Status,
            HoursPlayed = dto.HoursPlayed,
            Rating = dto.Rating,

            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Notes = dto.Notes,

            CreatedAt = DateTime.UtcNow
        };

        _context.UserGames.Add(userGame);

        // 🏷️ Tags (se tiver)
        if (dto.Tags != null && dto.Tags.Any())
        {
            foreach (var tagName in dto.Tags)
            {
                var tag = await _context.Tags
                    .FirstOrDefaultAsync(t => t.Name == tagName);

                if (tag == null)
                {
                    tag = new Tag { Name = tagName };
                    _context.Tags.Add(tag);
                }

                _context.UserGameTags.Add(new UserGameTag
                {
                    UserGame = userGame,
                    Tag = tag
                });
            }
        }

        await _context.SaveChangesAsync();
    }
}
