using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

// SRP: `CreateBillDto` has a single responsibility — represent the payload required to create a bill.
// DRY: validation attributes are colocated here so controllers/services don't repeat the same checks.
public class CreateBillDto
{
    [Required]
    public int CustomerId { get; set; }

    [Required]
    [MinLength(1)]
    public List<BillItemDto> Items { get; set; } = new();
}

// SRP: `BillItemDto` is a focused data carrier for a single line item.
// OCP: To extend billing behavior (additional fields) add a new DTO or a derived DTO rather than change consumers.
public class BillItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }
}

// Notes on other SOLID principles:
// - LSP: not applicable here (no inheritance/interfaces used).
// - ISP: not applicable for simple DTOs (no fat interfaces to split).
// - DIP: DTOs are passive data structures; dependency inversion applies at service/controller boundaries, not inside DTOs.