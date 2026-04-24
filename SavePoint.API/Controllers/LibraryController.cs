using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavePoint.Application.Interface;
using System.Security.Claims;

namespace SavePoint.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LibraryController : ControllerBase
{
    private readonly ILibraryService _service;

    public LibraryController(ILibraryService service)
    {
        _service = service;
    }

    [HttpPost("add")]
    public async Task<IActionResult> Add(AddGameToLibraryDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        await _service.AddGameAsync(userId, dto);

        return Ok();
    }
}
