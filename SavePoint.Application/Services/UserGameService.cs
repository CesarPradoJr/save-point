using Microsoft.EntityFrameworkCore;
using SavePoint.Application.DTOs;
using SavePoint.Application.Interface;
using SavePoint.Domain.Entities;
using SavePoint.Domain.Enums;
using SavePoint.Infrastructure.Data;
using System.Diagnostics;

namespace SavePoint.Application.Services;

public class UserGameService : IUserGameService
{
    private readonly SavePointDbContext _context;
    private readonly IIgdbService _igdbService;

    public UserGameService(SavePointDbContext context, IIgdbService igdbService)
    {
        _context = context;
        _igdbService = igdbService;
    }

    public async Task<UserGameResponseDto> CreateAsync(int userId, CreateUserGameDto dto)
    {
        // Validações
        if (dto.Rating.HasValue)
        {
            if (dto.Rating < 0.5m || dto.Rating > 5m)
                throw new Exception("Rating deve ser entre 0.5 e 5");

            if (dto.Rating % 0.5m != 0)
                throw new Exception("Rating deve ser múltiplo de 0.5");
        }

        if (dto.StartDate.HasValue && dto.EndDate.HasValue && dto.EndDate < dto.StartDate)
            throw new Exception("Data de término não pode ser menor que a de início");

        if (dto.Status == GameStatus.Completed && dto.EndDate == null)
            dto.EndDate = DateTime.UtcNow;

        // Buscar game no banco
        var game = await _context.Games
            .FirstOrDefaultAsync(g => g.ExternalID == dto.ExternalId);

        // Buscar no RAWG se não existir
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
                    : null
            };

            _context.Games.Add(game);
            await _context.SaveChangesAsync();
        }

        // Evitar duplicado
        var exists = await _context.UserGames
            .AnyAsync(x => x.UserId == userId && x.GameId == game.Id);

        if (exists)
            throw new Exception("Jogo já está na biblioteca");

        // Criar UserGame
        var userGame = new UserGame
        {
            UserId = userId,
            GameId = game.Id,

            Status = dto.Status,
            HoursPlayed = dto.HoursPlayed,
            Rating = dto.Rating,

            StartDate = dto.StartDate.HasValue
                ? DateTime.SpecifyKind(dto.StartDate.Value, DateTimeKind.Utc)
                : null,

            EndDate = dto.EndDate.HasValue
                ? DateTime.SpecifyKind(dto.EndDate.Value, DateTimeKind.Utc)
                : null,

            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.UserGames.Add(userGame);

        // Tags
        var tagList = new List<string>();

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

                tagList.Add(tag.Name);
            }
        }

        await _context.SaveChangesAsync();

        return new UserGameResponseDto
        {
            Id = userGame.Id,
            GameId = game.Id,
            GameName = game.Name,
            CoverUrl = game.CoverUrl,

            Status = userGame.Status,
            HoursPlayed = userGame.HoursPlayed,
            Rating = userGame.Rating,

            StartDate = userGame.StartDate,
            EndDate = userGame.EndDate,
            Notes = userGame.Notes,

            Tags = tagList,

            CreatedAt = userGame.CreatedAt,
            UpdatedAt = userGame.UpdatedAt
        };
    }

    public async Task<List<UserGameResponseDto>> GetAllAsync(int userId)
    {
        var userGames = await _context.UserGames
            .Where(x => x.UserId == userId)
            .Include(ug => ug.Game)
            .Include(ug => ug.UserGameTags)
                .ThenInclude(ugt => ugt.Tag)
            .ToListAsync();

        return userGames.Select(ug => new UserGameResponseDto
        {
            Id = ug.Id,
            GameId = ug.GameId,
            GameName = ug.Game.Name,
            CoverUrl = ug.Game.CoverUrl,

            Status = ug.Status,
            HoursPlayed = ug.HoursPlayed,
            Rating = ug.Rating,

            StartDate = ug.StartDate,
            EndDate = ug.EndDate,

            Notes = ug.Notes,

            Tags = ug.UserGameTags
                .Select(t => t.Tag.Name)
                .ToList()
        }).ToList();
    }

    public async Task<UserGameResponseDto> UpdateAsync(int id, int userId, UpdateUserGameDto dto)
    {
        var userGame = await _context.UserGames
            .Include(ug => ug.UserGameTags)
                .ThenInclude(ugt => ugt.Tag)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (userGame == null)
            throw new Exception("Game não encontrado");

        // Validações
        if (dto.Rating.HasValue)
        {
            if (dto.Rating < 0.5m || dto.Rating > 5m)
                throw new Exception("Rating deve ser entre 0.5 e 5");

            if (dto.Rating % 0.5m != 0)
                throw new Exception("Rating deve ser múltiplo de 0.5");
        }

        if (dto.StartDate.HasValue && dto.EndDate.HasValue && dto.EndDate < dto.StartDate)
            throw new Exception("Data inválida");

        // Atualização parcial
        if (dto.Status.HasValue)
            userGame.Status = dto.Status.Value;

        if (dto.HoursPlayed.HasValue)
            userGame.HoursPlayed = dto.HoursPlayed;

        if (dto.Rating.HasValue)
            userGame.Rating = dto.Rating;

        if (dto.StartDate.HasValue)
            userGame.StartDate = DateTime.SpecifyKind(dto.StartDate.Value, DateTimeKind.Utc);

        if (dto.EndDate.HasValue)
            userGame.EndDate = DateTime.SpecifyKind(dto.EndDate.Value, DateTimeKind.Utc);

        if (dto.Notes != null)
            userGame.Notes = dto.Notes;

        // Atualizar tags
        if (dto.Tags != null)
        {
            _context.UserGameTags.RemoveRange(userGame.UserGameTags);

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
                    UserGameId = userGame.Id,
                    Tag = tag
                });
            }
        }

        userGame.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new UserGameResponseDto
        {
            Id = userGame.Id,
            GameId = userGame.Id,
            GameName = userGame.Game?.Name ?? "",
            CoverUrl = userGame.Game?.CoverUrl,

            Status = userGame.Status,
            HoursPlayed = userGame.HoursPlayed,
            Rating = userGame.Rating,

            StartDate = userGame.StartDate,
            EndDate = userGame.EndDate,
            Notes = userGame.Notes,

            Tags = userGame.UserGameTags
                .Select(t => t.Tag.Name)
                .ToList(),

            CreatedAt = userGame.CreatedAt,
            UpdatedAt = userGame.UpdatedAt
        };
    }

    public async Task DeleteAsync(int id, int userId)
    {
        var userGame = await _context.UserGames
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (userGame == null)
        {
            throw new Exception("Game não encontrado");
        }

        _context.UserGames.Remove(userGame);
        await _context.SaveChangesAsync();
    }

    public async Task<List<UserGame>> GetByUser(int userId)
    {
        return await _context.UserGames
            .Where(x => x.UserId == userId)
            .ToListAsync();
    }
}