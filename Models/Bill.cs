using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApi.Models;

public class Bill
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmount { get; set; }
    public DateTime BillDate { get; set; }

    public PaymentStatus Status { get; set; } // <-- ADD THIS PROPERTY

    public ICollection<BillItem> Items { get; set; } = new List<BillItem>();
}