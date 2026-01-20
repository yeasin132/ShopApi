using System.Collections.Generic;
using System.Threading.Tasks;
using ShopApi.Models.Dtos;

namespace ShopApi.Services;

// ISP: Interface is narrow and focused on inventory operations.
public interface IInventoryService
{
    Task<IEnumerable<InventoryItemDto>> GetAllAsync();
    Task<InventoryItemDto?> AddAsync(InventoryItemDto dto);
    Task<bool> UpdateAsync(decimal productId, InventoryItemDto dto);
    Task<bool> DeleteAsync(decimal productId);
    Task<bool> ExistsAsync(decimal productId);
}
