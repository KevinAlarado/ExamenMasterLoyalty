using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MasterLoyaltyBusiness.DTOs.Articulo;
using MasterLoyaltyBusiness.Interfaces;

namespace ExamenMasterLoyalty.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticuloController : ControllerBase
{
    private readonly IArticuloService _service;
    public ArticuloController(IArticuloService service) => _service = service;

    [HttpGet]
    [AllowAnonymous]   // catálogo público
    public async Task<ActionResult<IReadOnlyList<ArticuloDto>>> GetAll(CancellationToken ct) =>
        Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ArticuloDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _service.GetByIdAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet("{id:int}/tiendas")]
    [AllowAnonymous]
    public async Task<ActionResult<ArticuloConTiendasDto>> GetWithTiendas(int id, CancellationToken ct)
    {
        var dto = await _service.GetWithTiendasAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ArticuloDto>> Create([FromBody] CreateArticuloDto dto, CancellationToken ct)
    {
        try
        {
            var created = await _service.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.ArticuloId }, created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ArticuloDto>> Update(int id, [FromBody] UpdateArticuloDto dto, CancellationToken ct)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto, ct);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ok = await _service.DeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }
}