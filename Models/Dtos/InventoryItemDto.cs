namespace ShopApi.Models.Dtos;

public class InventoryItemDto
{
    public int Id { get; set; }
    public decimal ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal StockAvailable { get; set; }
    public decimal RecordStock { get; set; }
    public decimal PricePerPiece { get; set; }
}
