using Microsoft.AspNetCore.Mvc;
using ShopApi.Services;
using ShopApi.Models.Dtos;

namespace ShopApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InventoryController : ControllerBase
{
    // SRP: Controller handles HTTP concerns only and delegates business logic to the service.
    // DIP: Depends on IInventoryService (abstraction) instead of a concrete DbContext.
    private readonly IInventoryService _service;

    public InventoryController(IInventoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InventoryItemDto>>> GetInventoryItems()
    {
        var items = await _service.GetAllAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<InventoryItemDto>> AddInventoryItem(InventoryItemDto item)
    {
        var added = await _service.AddAsync(item);
        if (added is null)
        {
            return Conflict("An inventory item with this Product ID already exists.");
        }

        return CreatedAtAction(nameof(GetInventoryItems), new { id = added.Id }, added);
    }

    [HttpPut("{productId}")]
    public async Task<IActionResult> UpdateInventoryItem(decimal productId, InventoryItemDto item)
    {
        if (productId != item.ProductId)
        {
            return BadRequest("Product ID in URL must match Product ID in body.");
        }

        var exists = await _service.ExistsAsync(productId);
        if (!exists)
        {
            return NotFound();
        }

        var ok = await _service.UpdateAsync(productId, item);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{productId}")]
    public async Task<IActionResult> DeleteInventoryItem(decimal productId)
    {
        var ok = await _service.DeleteAsync(productId);
        return ok ? NoContent() : NotFound();
    }
}