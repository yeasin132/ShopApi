using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization; // <-- ADD THIS using directive

namespace ShopApi.Models;

public class BillItem
{
    public int Id { get; set; }
    public int BillId { get; set; }

    [JsonIgnore] // <-- ADD THIS ATTRIBUTE
    public Bill? Bill { get; set; }

    public int InventoryItemId { get; set; }
    public InventoryItem? InventoryItem { get; set; }

    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }
}