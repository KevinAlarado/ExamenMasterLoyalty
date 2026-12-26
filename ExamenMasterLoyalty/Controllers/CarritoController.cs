using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MasterLoyaltyBusiness.DTOs.Carrito;
using MasterLoyaltyBusiness.Interfaces;

namespace ExamenMasterLoyalty.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CarritoController : ControllerBase
{
    private readonly ICarritoService _service;
    public CarritoController(ICarritoService service) => _service = service;

    private int ClienteId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<CarritoDto>> Get(CancellationToken ct) =>
        Ok(await _service.GetCarritoAsync(ClienteId, ct));

    [HttpPost("items")]
    public async Task<ActionResult<CarritoDto>> AddItem([FromBody] AddCarritoItemDto dto, CancellationToken ct)
    {
        try { return Ok(await _service.AddItemAsync(ClienteId, dto, ct)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("items/{articuloId:int}")]
    public async Task<ActionResult<CarritoDto>> UpdateItem(int articuloId, [FromBody] UpdateCarritoItemDto dto, CancellationToken ct)
    {
        try { return Ok(await _service.UpdateItemAsync(ClienteId, articuloId, dto, ct)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("items/{articuloId:int}")]
    public async Task<ActionResult<CarritoDto>> RemoveItem(int articuloId, CancellationToken ct) =>
        Ok(await _service.RemoveItemAsync(ClienteId, articuloId, ct));

    [HttpDelete]
    public async Task<ActionResult<CarritoDto>> Clear(CancellationToken ct) =>
        Ok(await _service.ClearAsync(ClienteId, ct));

    [HttpPost("checkout")]
    public async Task<ActionResult<CompraResultDto>> Checkout(CancellationToken ct)
    {
        try { return Ok(await _service.CheckoutAsync(ClienteId, ct)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("historial")]
    public async Task<ActionResult<IReadOnlyList<HistorialCompraDto>>> Historial(CancellationToken ct) =>
        Ok(await _service.GetHistorialAsync(ClienteId, ct));
}