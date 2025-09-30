using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // <-- Add this

namespace ShopApi.Models;

public class InventoryItem
{
    public int Id { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    public int StockAvailable { get; set; }

    [Column(TypeName = "decimal(18, 2)")] // <-- Add this attribute
    public decimal RecordStock { get; set; }
}