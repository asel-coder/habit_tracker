using Microsoft.EntityFrameworkCore;
using Pawgress.Server.Data;
using Pawgress.Server.Models;
using System.Threading.Tasks;

namespace Pawgress.Server.Repositories;

public class GameStateRepository : IGameStateRepository
{
    private readonly AppDbContext _context;

    public GameStateRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GameState?> GetByUserIdAsync(string userId)
    {
        return await _context.GameStates
            .FirstOrDefaultAsync(gs => gs.UserId == userId);
    }

    public async Task AddAsync(GameState gameState)
    {
        await _context.GameStates.AddAsync(gameState);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}