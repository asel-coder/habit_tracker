using Microsoft.EntityFrameworkCore;
using Pawgress.Server.Models;

namespace Pawgress.Server.Data;

public class AppDbContext : DbContext
{
    public DbSet<GameState> GameStates { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}

