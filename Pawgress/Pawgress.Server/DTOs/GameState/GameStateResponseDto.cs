namespace Pawgress.Server.DTOs.GameState;

public class GameStateResponseDto
{
    public string? ActivePetId { get; set; }
    public string? ActiveBackgroundId { get; set; }
    public float Money { get; set; }
    public DateTime LastLogin { get; set; }
}