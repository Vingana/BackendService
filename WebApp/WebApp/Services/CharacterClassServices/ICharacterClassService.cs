using WebApp.DTO.CharacterClass;

namespace WebApp.Services.CharacterClassServices;

public interface ICharacterClassService
{
    Task<List<CharacterClassDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<CharacterClassDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<CharacterClassDto> CreateAsync(CharacterClassCreateDto dto, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, CharacterClassUpdateDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}