 using Microsoft.AspNetCore.Mvc;
using SavePoint.Application.Interface;

namespace SavePoint.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExternalGamesController : ControllerBase
{
    private readonly IIgdbService _igdbService;

    public ExternalGamesController(IIgdbService igdbService)
    {
        _igdbService = igdbService;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(string query)
    {
            var result = await _igdbService.SearchGamesAsync(query);
            return Ok(result);
    }
}
