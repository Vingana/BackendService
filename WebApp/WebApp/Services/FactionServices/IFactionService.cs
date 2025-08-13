using WebApp.DTO.Faction;

namespace WebApp.Services.FactionServices;

public interface IFactionService
{
    Task<List<FactionDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<FactionDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<FactionDto> CreateAsync(FactionCreateDto dto, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, FactionUpdateDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}