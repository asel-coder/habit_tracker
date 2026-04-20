using System.Threading.Tasks;
using Pawgress.Server.Models;

namespace Pawgress.Server.Services;

public interface IGameStateService
{
    Task<GameState> GetOrCreateGameStateAsync(string userId);
}
