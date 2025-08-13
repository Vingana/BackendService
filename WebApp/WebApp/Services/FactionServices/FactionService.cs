using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApp.Data;
using WebApp.DTO.Faction;
using WebApp.Models;

namespace WebApp.Services.FactionServices;

public class FactionService : IFactionService
{
    private readonly ApplicationContext _context;

    public FactionService(ApplicationContext context)
    {
        _context = context;
    }

    private static Expression<Func<Faction, FactionDto>> ProjectToDto()
    {
        return f => new FactionDto
        {
            Id = f.Id,
            Name = f.Name,
            Description = f.Description
        };
    }

    public async Task<List<FactionDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Factions
            .AsNoTracking()
            .Select(ProjectToDto())
            .ToListAsync(cancellationToken);
    }

    public async Task<FactionDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Factions
            .AsNoTracking()
            .Where(f => f.Id == id)
            .Select(ProjectToDto())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<FactionDto> CreateAsync(FactionCreateDto dto, CancellationToken cancellationToken)
    {
        var faction = new Faction
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.Factions.Add(faction);
        await _context.SaveChangesAsync(cancellationToken);

        return await _context.Factions
            .AsNoTracking()
            .Where(f => f.Id == faction.Id)
            .Select(ProjectToDto())
            .FirstAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(int id, FactionUpdateDto dto, CancellationToken cancellationToken)
    {
        var faction = await _context.Factions.FindAsync(id, cancellationToken);
        if (faction == null)
            return false;

        faction.Name = dto.Name;
        faction.Description = dto.Description;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var faction = await _context.Factions.FindAsync(id, cancellationToken);
        if (faction == null)
            return false;

        _context.Factions.Remove(faction);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}