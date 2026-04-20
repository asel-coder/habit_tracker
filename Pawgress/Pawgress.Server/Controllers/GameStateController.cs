using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

using Pawgress.Server.Services;
using Pawgress.Server.DTOs.GameState;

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

        [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateGameState([FromBody] UpdateGameStateRequestDto request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

            try
        {
            await _service.UpdateGameStateAsync(userId, request);
            return Ok(new { success = true });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
        catch (Exception)
        {
            return NotFound(new { success = false });
        }
    }
}