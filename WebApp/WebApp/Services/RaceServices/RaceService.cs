using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApp.Data;
using WebApp.DTO.Race;
using WebApp.Models;

namespace WebApp.Services.RaceServices;

public class RaceService : IRaceService
{
    private readonly ApplicationContext _context;

    public RaceService(ApplicationContext context)
    {
        _context = context;
    }

    private static Expression<Func<Race, RaceDto>> ProjectToDto()
    {
        return r => new RaceDto
        {
            Id = r.Id,
            Name = r.Name,
            Description = r.Description
        };
    }

    public async Task<List<RaceDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Races
            .AsNoTracking()
            .Select(ProjectToDto())
            .ToListAsync(cancellationToken);
    }

    public async Task<RaceDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Races
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(ProjectToDto())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<RaceDto> CreateAsync(RaceCreateDto dto, CancellationToken cancellationToken)
    {
        var race = new Race
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.Races.Add(race);
        await _context.SaveChangesAsync(cancellationToken);

        return await _context.Races
            .AsNoTracking()
            .Where(r => r.Id == race.Id)
            .Select(ProjectToDto())
            .FirstAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(int id, RaceUpdateDto dto, CancellationToken cancellationToken)
    {
        var race = await _context.Races.FindAsync(id, cancellationToken);
        if (race == null)
            return false;

        race.Name = dto.Name;
        race.Description = dto.Description;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var race = await _context.Races.FindAsync(id, cancellationToken);
        if (race == null)
            return false;

        _context.Races.Remove(race);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}