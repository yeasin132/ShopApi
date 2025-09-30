using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

public class CreateBillDto
{
    [Required]
    public int CustomerId { get; set; }

    [Required]
    [MinLength(1)]
    public List<BillItemDto> Items { get; set; } = new();
}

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