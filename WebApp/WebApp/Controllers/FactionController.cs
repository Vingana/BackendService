using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Constants;
using WebApp.DTO.Faction;
using WebApp.Services.FactionServices;

[ApiController]
[Route("api/factions")]
public class FactionController : ControllerBase
{
    private readonly IFactionService _service;

    public FactionController(IFactionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<FactionDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FactionDto>> GetByIdAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [Authorize(Roles = RoleConstants.Admin)]
    [HttpPost]
    public async Task<ActionResult<FactionDto>> CreateAsync([FromBody] FactionCreateDto dto, CancellationToken cancellationToken)
    {
        var createdDto = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = createdDto.Id }, createdDto);
    }

    [Authorize(Roles = RoleConstants.Admin)]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] FactionUpdateDto dto, CancellationToken cancellationToken)
    {
        var success = await _service.UpdateAsync(id, dto, cancellationToken);
        if (success)
        {
            return NoContent();
        }
        else
        {
            return NotFound();
        }
    }

    [Authorize(Roles = RoleConstants.Admin)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var success = await _service.DeleteAsync(id, cancellationToken);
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