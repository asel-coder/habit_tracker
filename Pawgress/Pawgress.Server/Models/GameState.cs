namespace Pawgress.Server.Models;

public class GameState
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string UserId { get; set; }
    public User? User { get; set; }

    public float Money { get; set; }

    public string? ActiveBackground { get; set; }
    public string? ActivePetId { get; set; }

    public DateTime LastLogin { get; set; }
}

