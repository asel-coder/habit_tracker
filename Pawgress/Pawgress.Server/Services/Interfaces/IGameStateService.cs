using System.Threading.Tasks;
using Pawgress.Server.Models;
using Pawgress.Server.DTOs.GameState;

namespace Pawgress.Server.Services;

public interface IGameStateService
{
    Task<GameState> GetOrCreateGameStateAsync(string userId);
    Task UpdateGameStateAsync(string userId, UpdateGameStateRequestDto request);
      
    
}
