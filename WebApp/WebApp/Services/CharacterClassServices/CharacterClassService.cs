using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApp.Data;
using WebApp.DTO.CharacterClass;
using WebApp.Models;

namespace WebApp.Services.CharacterClassServices;

public class CharacterClassService : ICharacterClassService
{
    private readonly ApplicationContext _context;
    private readonly ILogger<CharacterClassService> _logger;

    public CharacterClassService(ApplicationContext context, ILogger<CharacterClassService> logger)
    {
        _context = context;
        _logger = logger;
    }

    private static Expression<Func<CharacterClass, CharacterClassDto>> ProjectToDto()
    {
        return cc => new CharacterClassDto
        {
            Id = cc.Id,
            Name = cc.Name,
            Description = cc.Description
        };
    }

    public async Task<List<CharacterClassDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.CharacterClasses
            .AsNoTracking()
            .Select(ProjectToDto())
            .ToListAsync(cancellationToken);
    }

    public async Task<CharacterClassDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.CharacterClasses
            .AsNoTracking()
            .Where(cc => cc.Id == id)
            .Select(ProjectToDto())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CharacterClassDto> CreateAsync(CharacterClassCreateDto dto, CancellationToken cancellationToken)
    {
        var cc = new CharacterClass
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.CharacterClasses.Add(cc);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating CharacterClass");
            throw;
        }

        return await _context.CharacterClasses
            .AsNoTracking()
            .Where(x => x.Id == cc.Id)
            .Select(ProjectToDto())
            .FirstAsync(cancellationToken);
    }


    public async Task<bool> UpdateAsync(int id, CharacterClassUpdateDto dto, CancellationToken cancellationToken)
    {
        var cc = await _context.CharacterClasses.FindAsync(id, cancellationToken);
        if (cc == null)
            return false;

        cc.Name = dto.Name;
        cc.Description = dto.Description;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var cc = await _context.CharacterClasses.FindAsync(id, cancellationToken);
        if (cc == null)
            return false;

        _context.CharacterClasses.Remove(cc);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}