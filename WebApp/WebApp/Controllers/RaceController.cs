using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Constants;
using WebApp.DTO.Race;
using WebApp.Services.RaceServices;

[ApiController]
[Route("api/races")]
public class RaceController : ControllerBase
{
    private readonly IRaceService _service;

    public RaceController(IRaceService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<RaceDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RaceDto>> GetByIdAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [Authorize(Roles = RoleConstants.Admin)]
    [HttpPost]
    public async Task<ActionResult<RaceDto>> CreateAsync([FromBody] RaceCreateDto dto, CancellationToken cancellationToken)
    {
        var createdDto = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = createdDto.Id }, createdDto);
    }

    [Authorize(Roles = RoleConstants.Admin)]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] RaceUpdateDto dto, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(id, dto, cancellationToken);
        return result ? NoContent() : NotFound();
    }

    [Authorize(Roles = RoleConstants.Admin)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _service.DeleteAsync(id, cancellationToken);
        return result ? NoContent() : NotFound();
    }
}