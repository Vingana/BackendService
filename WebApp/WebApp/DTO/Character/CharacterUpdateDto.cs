namespace WebApp.DTO.Character;

public class CharacterUpdateDto
{
    public string Name { get; set; } = null!;
    public int CharacterClassId { get; set; }
    public int RaceId { get; set; }
    public int FactionId { get; set; }
    public string? Description { get; set; }
}