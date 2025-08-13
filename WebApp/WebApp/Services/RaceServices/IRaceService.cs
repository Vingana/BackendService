using WebApp.DTO.Race;
using WebApp.Models;
namespace WebApp.Services.RaceServices;

public interface IRaceService
{
    Task<List<RaceDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<RaceDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<RaceDto> CreateAsync(RaceCreateDto dto, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, RaceUpdateDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}