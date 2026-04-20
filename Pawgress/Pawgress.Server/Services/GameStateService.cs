using System;
using System.Threading.Tasks;

using Pawgress.Server.Models;
using Pawgress.Server.Repositories;

namespace Pawgress.Server.Services;

public class GameStateService : IGameStateService
{
    private readonly IGameStateRepository _repository;

    public GameStateService(IGameStateRepository repository)
    {
        _repository = repository;
    }

    public async Task<GameState> GetOrCreateGameStateAsync(string userId)
    {
        var gameState = await _repository.GetByUserIdAsync(userId);

        // 🔥 Case: GameState does not exist → create it
        if (gameState == null)
        {
            gameState = new GameState
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                Money = 0,
                ActivePetId = null,
                ActiveBackground = null,
                LastLogin = DateTime.UtcNow
            };

            await _repository.AddAsync(gameState);
            await _repository.SaveChangesAsync();

            return gameState;
        }

        // 🔥 Fix invalid data (edge cases)

        bool needsUpdate = false;

        // Money should not be negative
        if (gameState.Money < 0)
        {
            gameState.Money = 0;
            needsUpdate = true;
        }

        // LastLogin should not be default
        if (gameState.LastLogin == default)
        {
            gameState.LastLogin = DateTime.UtcNow;
            needsUpdate = true;
        }

        // Save only if something changed
        if (needsUpdate)
        {
            await _repository.SaveChangesAsync();
        }

        return gameState;
    }
}