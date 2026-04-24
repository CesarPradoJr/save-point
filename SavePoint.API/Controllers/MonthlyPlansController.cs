using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavePoint.Application.DTOs;
using SavePoint.Application.Interface;
using System.Security.Claims;

namespace SavePoint.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MonthlyPlansController : ControllerBase
{
    private readonly IMonthlyPlanService _service;

    public MonthlyPlansController(IMonthlyPlanService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMonthlyPlanDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var result = await _service.CreateAsync(userId, dto);

        return Ok(result);
    }

    [HttpPost("add-game")]
    public async Task<IActionResult> AddGame(AddGameToPlanDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        await _service.AddGameAsync(userId, dto);

        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var result = await _service.GetAllAsync(userId);

        return Ok(result);
    }

}
