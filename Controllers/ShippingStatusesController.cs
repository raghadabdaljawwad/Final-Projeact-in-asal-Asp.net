using ECOMMERCESYSTEMAPI.Models;
using ECOMMERCESYSTEMAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECOMMERCESYSTEMAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShippingStatusesController : ControllerBase
{
    private readonly IShippingStatusService _shippingStatusService;

    public ShippingStatusesController(IShippingStatusService shippingStatusService) =>
        _shippingStatusService = shippingStatusService;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _shippingStatusService.GetAllShippingStatusesAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var status = await _shippingStatusService.GetShippingStatusByIdAsync(id);
        if (status == null) return NotFound();
        return Ok(status);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ShippingStatus status)
    {
        await _shippingStatusService.AddShippingStatusAsync(status);
        return CreatedAtAction(nameof(GetById), new { id = status.Id }, status);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ShippingStatus status)
    {
        if (id != status.Id) return BadRequest();
        await _shippingStatusService.UpdateShippingStatusAsync(status);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _shippingStatusService.DeleteShippingStatusAsync(id);
        return NoContent();
    }
}
