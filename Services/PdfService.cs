using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using ShopApi.Models;

namespace ShopApi.Services;

public class PdfService : IPdfService
{
    public Task<string> GenerateBillPdfAsync(Bill bill)
    {
        var document = new PdfDocument();
        var page = document.AddPage();
        var gfx = XGraphics.FromPdfPage(page);

        // Define fonts with different sizes and styles
        var titleFont = new XFont("Arial", 16, XFontStyle.Bold);
        var headerFont = new XFont("Arial", 14, XFontStyle.Bold);
        var bodyFont = new XFont("Arial", 12, XFontStyle.Regular);
        var boldBodyFont = new XFont("Arial", 12, XFontStyle.Bold);

        // Define colors
        var darkBlue = XColor.FromArgb(0, 51, 102); // Dark blue for title
        var darkGray = XColor.FromArgb(64, 64, 64); // Dark gray for items
        var green = XColor.FromArgb(0, 128, 0); // Green for total

        // Page dimensions
        var pageWidth = page.Width;
        var pageHeight = page.Height;

        // Draw border around the content area
        var borderPen = new XPen(XColors.Black, 1);
        var contentRect = new XRect(40, 40, pageWidth - 80, pageHeight - 80);
        gfx.DrawRectangle(borderPen, contentRect);

        // Title - Centered, larger, bold, dark blue
        var titleText = "Payment Slip";
        var titleSize = gfx.MeasureString(titleText, titleFont);
        var titleX = (pageWidth - titleSize.Width) / 2;
        gfx.DrawString(titleText, titleFont, new XSolidBrush(darkBlue), new XPoint(titleX, 70));

        // Bill Info Section
        var yPos = 120;
        var labelWidth = 100; // Width for labels to align values

        gfx.DrawString("Bill ID:", boldBodyFont, XBrushes.Black, new XPoint(60, yPos));
        gfx.DrawString($"{bill.Id}", bodyFont, XBrushes.Black, new XPoint(60 + labelWidth, yPos));
        yPos += 25;

        gfx.DrawString("Customer:", boldBodyFont, XBrushes.Black, new XPoint(60, yPos));
        gfx.DrawString($"{bill.Customer?.Name}", bodyFont, XBrushes.Black, new XPoint(60 + labelWidth, yPos));
        yPos += 25;

        gfx.DrawString("Date:", boldBodyFont, XBrushes.Black, new XPoint(60, yPos));
        gfx.DrawString($"{bill.BillDate:yyyy-MM-dd}", bodyFont, XBrushes.Black, new XPoint(60 + labelWidth, yPos));
        yPos += 25;

        gfx.DrawString("Status:", boldBodyFont, XBrushes.Black, new XPoint(60, yPos));
        gfx.DrawString($"{bill.Status}", bodyFont, XBrushes.Black, new XPoint(60 + labelWidth, yPos));
        yPos += 40;

        // Horizontal line separator
        var linePen = new XPen(XColors.Gray, 1);
        gfx.DrawLine(linePen, 60, yPos, pageWidth - 60, yPos);
        yPos += 30;

        // Items Header
        gfx.DrawString("Items:", headerFont, XBrushes.Black, new XPoint(60, yPos));
        yPos += 25;

        // Items List
        foreach (var item in bill.Items)
        {
            var itemText = $"{item.ItemName} - Qty: {item.Quantity} - Price: {item.Price:C}";
            gfx.DrawString(itemText, bodyFont, new XSolidBrush(darkGray), new XPoint(60, yPos));
            yPos += 20;
        }

        yPos += 20;

        // Total Amount - Bold, green, larger font
        var totalText = $"Total Amount: {bill.TotalAmount:C}";
        gfx.DrawString(totalText, headerFont, new XSolidBrush(green), new XPoint(60, yPos));

        var fileName = $"Bill_{bill.Id}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
        var filePath = Path.Combine(Path.GetTempPath(), fileName);
        document.Save(filePath);

        return Task.FromResult(filePath);
    }
}
