using System.Threading.Tasks;
using Pawgress.Server.Models;

namespace Pawgress.Server.Repositories;

public interface IGameStateRepository
{
    Task<GameState?> GetByUserIdAsync(string userId);
    Task AddAsync(GameState gameState);
    Task SaveChangesAsync();
}