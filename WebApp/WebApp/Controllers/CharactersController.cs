using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTO.Character;
using WebApp.Services.CharacterServices;

[ApiController]
[Route("api/characters")]
[Authorize]
public class CharactersController : ControllerBase
{
    private readonly ICharacterService _characterService;

    public CharactersController(ICharacterService characterService)
    {
        _characterService = characterService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CharacterDto>>> GetAllCharacters(CancellationToken cancellationToken)
    {
        var characters = await _characterService.GetAllAsync(cancellationToken);
        return Ok(characters);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CharacterDto>> GetCharacterById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var character = await _characterService.GetByIdAsync(id, cancellationToken);
        if (character == null)
            return NotFound();

        return Ok(character);
    }

    [HttpPost]
    public async Task<ActionResult<CharacterDto>> CreateCharacter([FromBody] CharacterCreateDto dto, CancellationToken cancellationToken)
    {
        var createdDto = await _characterService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetCharacterById), new { id = createdDto.Id }, createdDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCharacter([FromRoute] int id, [FromBody] CharacterUpdateDto dto, CancellationToken cancellationToken)
    {
        var success = await _characterService.UpdateAsync(id, dto, cancellationToken);

        if (success)
        {
            return NoContent();
        }
        else
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCharacter([FromRoute] int id, CancellationToken cancellationToken)
    {
        var success = await _characterService.DeleteAsync(id, cancellationToken);

        if (success)
        {
            return NoContent();
        }
        else
        {
            return NotFound();
        }
    }
}