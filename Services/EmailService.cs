using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using ShopApi.Models;

namespace ShopApi.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendBillEmailAsync(Bill bill, string pdfPath)
    {
        var emailSettings = _configuration.GetSection("EmailSettings");

        // Skip if email settings are not configured (placeholders)
        if (emailSettings["SenderEmail"] == "your-email@gmail.com" || string.IsNullOrEmpty(emailSettings["SenderPassword"]))
        {
            Console.WriteLine("Email settings not configured. Skipping email send.");
            return;
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Shop API", emailSettings["SenderEmail"]));
        message.To.Add(new MailboxAddress(bill.Customer?.Name ?? "Customer", bill.Customer?.Email ?? ""));
        message.Subject = $"Payment Slip for Bill #{bill.Id}";

        var bodyBuilder = new BodyBuilder();
        bodyBuilder.TextBody = $"Dear {bill.Customer?.Name},\n\nYour payment has been processed successfully.\n\nBill Details:\n- Bill ID: {bill.Id}\n- Total Amount: {bill.TotalAmount:C}\n- Date: {bill.BillDate}\n\nPlease find the attached payment slip.\n\nThank you for your business!";

        if (File.Exists(pdfPath))
        {
            bodyBuilder.Attachments.Add(pdfPath);
        }

        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(emailSettings["SmtpServer"], int.Parse(emailSettings["SmtpPort"] ?? "587"), SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(emailSettings["SenderEmail"], emailSettings["SenderPassword"]);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
