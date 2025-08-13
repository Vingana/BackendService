using WebApp.DTO.Character;

namespace WebApp.Services.CharacterServices;

public interface ICharacterService
{
    Task<IEnumerable<CharacterDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<CharacterDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<CharacterDto> CreateAsync(CharacterCreateDto dto, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, CharacterUpdateDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}