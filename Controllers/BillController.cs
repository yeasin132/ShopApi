using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BillController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IPdfService _pdfService;
    private readonly IEmailService _emailService;

    public BillController(ApplicationDbContext context, IPdfService pdfService, IEmailService emailService)
    {
        _context = context;
        _pdfService = pdfService;
        _emailService = emailService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Bill>>> GetBills()
    {
        return await _context.Bills
            .Include(b => b.Customer)
            .Include(b => b.Items)
            .ThenInclude(i => i.InventoryItem)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Bill>> CreateBill([FromBody] CreateBillDto createBillDto)
    {
        // 1. Validate Customer
        var customer = await _context.Customers.FindAsync(createBillDto.CustomerId);
        if (customer == null)
        {
            return BadRequest("Invalid Customer ID.");
        }

        var billItems = new List<BillItem>();
        decimal totalAmount = 0;

        // 2. Validate Inventory and prepare BillItems
        foreach (var itemDto in createBillDto.Items)
        {
            var inventoryItem = await _context.InventoryItems
                .FirstOrDefaultAsync(i => i.ProductId == itemDto.ProductId);

            if (inventoryItem == null)
            {
                return BadRequest($"Product with ID {itemDto.ProductId} not found.");
            }

            if (inventoryItem.StockAvailable < itemDto.Quantity)
            {
                return BadRequest($"Insufficient stock for {inventoryItem.ProductName}. Available: {inventoryItem.StockAvailable}, Requested: {itemDto.Quantity}.");
            }

            // Decrease stock
            inventoryItem.StockAvailable -= itemDto.Quantity;

            billItems.Add(new BillItem
            {
                InventoryItemId = inventoryItem.Id,
                ItemName = inventoryItem.ProductName,
                Quantity = itemDto.Quantity,
                Price = inventoryItem.PricePerPiece
            });

            totalAmount += itemDto.Quantity * inventoryItem.PricePerPiece;
        }

        // 3. Create the Bill
        var newBill = new Bill
        {
            CustomerId = createBillDto.CustomerId,
            BillDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            Status = PaymentStatus.Paid, // <-- THIS LINE WAS ADDED
            Items = billItems
        };

        _context.Bills.Add(newBill);
        await _context.SaveChangesAsync();

        // 4. Generate PDF and send email in background for better responsiveness
        _ = Task.Run(async () =>
        {
            try
            {
                var pdfPath = await _pdfService.GenerateBillPdfAsync(newBill);
                await _emailService.SendBillEmailAsync(newBill, pdfPath);
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the bill creation
                Console.WriteLine($"Error generating PDF or sending email: {ex.Message}");
            }
        });

        return CreatedAtAction(nameof(GetBills), new { id = newBill.Id }, newBill);
    }
}