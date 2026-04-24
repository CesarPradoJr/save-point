using Microsoft.AspNetCore.Mvc;
using SavePoint.Application.DTOs;
using SavePoint.Application.Interface;

namespace SavePoint.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly IGameService _gameService;

    public GamesController(IGameService gameService)
    {
        _gameService = gameService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateGameDto dto)
    {
        var game = await _gameService.CreateAsync(dto);
        return Ok(game);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var games = await _gameService.GetAllAsync();
        return Ok(games);
    }
}
