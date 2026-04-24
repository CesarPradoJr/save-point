using SavePoint.Application.DTOs;

public interface IIgdbService
{
    Task<List<IgdbGameDto>> SearchGamesAsync(string query);
    Task<IgdbGameDto?> GetByIdAsync(int externalId);
}