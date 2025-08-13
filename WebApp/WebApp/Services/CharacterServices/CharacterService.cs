using System.Linq.Expressions;
using WebApp.Data;
using WebApp.DTO.Character;
using WebApp.Models;
using WebApp.Services.CharacterServices;
using WebApp.Services.Shared;
using Microsoft.EntityFrameworkCore;

public class CharacterService : ICharacterService
{
    private readonly ApplicationContext _context;
    private readonly IUserContextService _userContextService;

    public CharacterService(ApplicationContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    private int UserId => _userContextService.GetUserIdOrThrow();

    private static Expression<Func<Character, CharacterDto>> ProjectToDto()
    {
        return c => new CharacterDto
        {
            Id = c.Id,
            Name = c.Name,
            CharacterClass = c.CharacterClass.Name,
            Race = c.Race.Name,
            Faction = c.Faction.Name,
            Description = c.Description
        };
    }

    public async Task<IEnumerable<CharacterDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Characters
            .Where(c => c.UserId == UserId)
            .Select(ProjectToDto())
            .ToListAsync(cancellationToken);
    }

    public async Task<CharacterDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Characters
            .Where(c => c.Id == id && c.UserId == UserId)
            .Select(ProjectToDto())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CharacterDto> CreateAsync(CharacterCreateDto dto, CancellationToken cancellationToken)
    {
        var character = new Character
        {
            Name = dto.Name,
            UserId = UserId,
            CharacterClassId = dto.CharacterClassId,
            RaceId = dto.RaceId,
            FactionId = dto.FactionId,
            Description = dto.Description
        };

        _context.Characters.Add(character);
        await _context.SaveChangesAsync(cancellationToken);

        return await _context.Characters
            .Where(c => c.Id == character.Id)
            .Select(ProjectToDto())
            .FirstAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(int id, CharacterUpdateDto dto, CancellationToken cancellationToken)
    {
        var character = await _context.Characters
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId, cancellationToken);

        if (character == null)
            return false;

        character.Name = dto.Name;
        character.CharacterClassId = dto.CharacterClassId;
        character.RaceId = dto.RaceId;
        character.FactionId = dto.FactionId;
        character.Description = dto.Description;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var character = await _context.Characters
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId, cancellationToken);

        if (character == null)
            return false;

        _context.Characters.Remove(character);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}