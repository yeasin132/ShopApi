using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data; // CORRECTED NAMESPACE
using ShopApi.Models;

namespace ShopApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InventoryController : ControllerBase
{
    // CORRECTED: Removed the incorrect 'ShopAuthApi.Data' prefix
    private readonly ApplicationDbContext _context;

    public InventoryController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InventoryItem>>> GetInventoryItems()
    {
        return await _context.InventoryItems.OrderBy(i => i.ProductId).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<InventoryItem>> AddInventoryItem(InventoryItem item)
    {
        if (await _context.InventoryItems.AnyAsync(i => i.ProductId == item.ProductId))
        {
            return Conflict("An inventory item with this Product ID already exists.");
        }

        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetInventoryItems), new { id = item.Id }, item);
    }

    [HttpPut("{productId}")]
    public async Task<IActionResult> UpdateInventoryItem(int productId, InventoryItem item)
    {
        if (productId != item.ProductId)
        {
            return BadRequest("Product ID in URL must match Product ID in body.");
        }

        var existingItem = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);
        if (existingItem == null)
        {
            return NotFound();
        }

        existingItem.ProductName = item.ProductName;
        existingItem.StockAvailable = item.StockAvailable;
        existingItem.RecordStock = item.RecordStock;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.InventoryItems.Any(e => e.ProductId == productId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        return NoContent();
    }

    [HttpDelete("{productId}")]
    public async Task<IActionResult> DeleteInventoryItem(int productId)
    {
        var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);
        if (item == null)
        {
            return NotFound();
        }

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}