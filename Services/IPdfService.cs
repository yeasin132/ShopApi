using ShopApi.Models;

namespace ShopApi.Services;

public interface IPdfService
{
    Task<string> GenerateBillPdfAsync(Bill bill);
}
