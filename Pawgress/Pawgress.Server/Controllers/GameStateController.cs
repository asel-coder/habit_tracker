using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

using Pawgress.Server.Services;
using Pawgress.Server.Dtos;

namespace Pawgress.Server.Controllers;

[ApiController]
[Route("api/game-state")]
public class GameStateController : ControllerBase
{
    private readonly IGameStateService _service;

    public GameStateController(IGameStateService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetGameState()
    {
        // 🔐 Extract user ID
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var gameState = await _service.GetOrCreateGameStateAsync(userId);

        // 📦 Map to DTO
        var response = new GameStateResponseDto
        {
            ActivePetId = gameState.ActivePetId,
            ActiveBackgroundId = gameState.ActiveBackground,
            Money = gameState.Money,
            LastLogin = gameState.LastLogin
        };

        return Ok(response);
    }
}