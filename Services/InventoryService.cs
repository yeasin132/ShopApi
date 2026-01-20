using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Models.Dtos;

namespace ShopApi.Services;

public class InventoryService : IInventoryService
{
    // SRP: this service encapsulates business and data access logic for InventoryItem.
    // OCP/ISP: the IInventoryService interface allows extension without changing consumers.
    private readonly ApplicationDbContext _context;
    public InventoryService(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<InventoryItemDto>> GetAllAsync()
    {
        return await _context.InventoryItems
            .AsNoTracking()
            .OrderBy(i => i.ProductId)
            .Select(i => new InventoryItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                 // Ensure DTO uses a decimal for StockAvailable to avoid precision loss.
                StockAvailable = i.StockAvailable,
                RecordStock = i.RecordStock,
                PricePerPiece = i.PricePerPiece
            })
            .ToListAsync();
    }

    public async Task<InventoryItemDto?> AddAsync(InventoryItemDto dto)
    {
        if (await _context.InventoryItems.AnyAsync(i => i.ProductId == dto.ProductId))
            return null;

        var entity = new InventoryItem
        {
            ProductId = dto.ProductId,
            ProductName = dto.ProductName,
            StockAvailable = dto.StockAvailable,
            RecordStock = dto.RecordStock,
            PricePerPiece = dto.PricePerPiece
        };

        _context.InventoryItems.Add(entity);
        await _context.SaveChangesAsync();

        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(decimal productId, InventoryItemDto dto)
    {
        var existing = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);
        if (existing == null) return false;

        existing.ProductName = dto.ProductName;
        existing.StockAvailable = dto.StockAvailable;
        existing.RecordStock = dto.RecordStock;
        existing.PricePerPiece = dto.PricePerPiece;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(decimal productId)
    {
        var existing = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);
        if (existing == null) return false;
        _context.InventoryItems.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<bool> ExistsAsync(decimal productId) =>
        _context.InventoryItems.AnyAsync(i => i.ProductId == productId);
}
