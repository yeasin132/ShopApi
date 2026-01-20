using ShopApi.Models;

namespace ShopApi.Services;

public interface IEmailService
{
    Task SendBillEmailAsync(Bill bill, string pdfPath);
}
