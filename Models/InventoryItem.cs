using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApi.Models
{
    public class InventoryItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        // Changed to decimal to match database column type
        public decimal ProductId { get; set; }

        [Required, StringLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal StockAvailable { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RecordStock { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerPiece { get; set; }
    }
}
