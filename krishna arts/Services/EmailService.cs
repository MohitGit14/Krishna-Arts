using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using krishna_arts.Models;

namespace krishna_arts.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string message);
        Task SendPaymentSuccessEmailAsync(string toEmail, string orderCode, decimal amount, string paymentMethod = "Online");
        Task<(bool Success, string Message)> TestSmtpConnectionAsync();
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string message)
        {
            // If settings are not configured, log and return false
            if (string.IsNullOrEmpty(_emailSettings.Host))
            {
                Console.WriteLine($"[SMTP ERROR] No Host Configured. Target: {toEmail}");
                return false;
            }

            try
            {
                using var client = new SmtpClient(_emailSettings.Host, _emailSettings.Port)
                {
                    UseDefaultCredentials = false, 
                    Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password),
                    EnableSsl = _emailSettings.EnableSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network, // Explicit network delivery
                    Timeout = 15000 // Increased timeout for server-side handshakes
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.FromAddress, _emailSettings.FromName),
                    Subject = subject,
                    Body = message,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
                Console.WriteLine($"[SMTP SUCCESS] Email delivered to {toEmail}");
                return true;
            }
            catch (SmtpException smtpEx)
            {
                Console.WriteLine($"[SMTP FAILURE] Status: {smtpEx.StatusCode} | Message: {smtpEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SYSTEM ERROR] Email Service failed: {ex.Message}");
                return false;
            }
        }

        public async Task SendPaymentSuccessEmailAsync(string toEmail, string orderCode, decimal amount, string paymentMethod = "Online")
        {
            bool isCod = paymentMethod.Contains("Cash") || paymentMethod.Contains("COD");
            var subject = isCod 
                ? $"Order Confirmed - Krishna Arts Gallery #{orderCode}"
                : $"Payment Successful - Krishna Arts Gallery #{orderCode}";
            
            var statusText = isCod ? "Order Placed (COD)" : "Payment Authenticated";
            var summaryLabel = isCod ? "Amount Due on Delivery" : "Amount Paid";
            var bodyIntro = isCod
                ? "We are delighted to confirm that <strong>your order has been successfully placed</strong>."
                : "We are delighted to confirm that <strong>your order payment has been successfully completed</strong>.";

            var message = $@"
                <div style='font-family: ""Times New Roman"", serif; max-width: 600px; margin: 0 auto; padding: 40px; border: 2px solid #7B2B3E; border-radius: 15px; color: #333; line-height: 1.6;'>
                    <div style='text-align: center; margin-bottom: 30px;'>
                        <h1 style='color: #7B2B3E; margin: 0; font-style: italic;'>Krishna Arts</h1>
                        <p style='font-size: 10px; text-transform: uppercase; letter-spacing: 2px; color: #999; margin-top: 5px;'>Heritage & Couture Registry</p>
                    </div>

                    <h2 style='color: #7B2B3E; border-bottom: 1px solid #eee; padding-bottom: 10px;'>{(isCod ? "Order Confirmed!" : "Payment Successful!")}</h2>
                    
                    <p>Dear Valued Patron,</p>
                    <p>{bodyIntro} Your unique heritage piece is now officially registered in our fulfillment queue.</p>

                    <div style='background-color: #fcf8f9; border-left: 4px solid #7B2B3E; padding: 20px; margin: 25px 0;'>
                        <p style='margin: 0; font-size: 14px;'><strong>Order Number:</strong> #{orderCode}</p>
                        <p style='margin: 0; font-size: 14px;'><strong>{summaryLabel}:</strong> ₹{amount:N0}</p>
                        <p style='margin: 0; font-size: 14px;'><strong>Status:</strong> {statusText}</p>
                    </div>

                    <p>Our artisans are now beginning the curation process for your shipment. You will receive a separate notification once your package has been dispatched from our gallery.</p>

                    <div style='margin-top: 40px; border-top: 1px solid #eee; padding-top: 20px;'>
                        <p style='margin: 0; font-style: italic; color: #7B2B3E;'>Best Regards,</p>
                        <p style='margin: 0; font-weight: bold;'>Boutique Administrator</p>
                        <p style='margin: 0; font-size: 12px; color: #888;'>Krishna Arts Heritage Gallery | 2026</p>
                    </div>
                </div>";

            await SendEmailAsync(toEmail, subject, message);
        }


        // --- DIAGNOSTIC TOOL ---
        public async Task<(bool Success, string Message)> TestSmtpConnectionAsync()
        {
            if (string.IsNullOrEmpty(_emailSettings.Host))
                return (false, "Configuration: SMTP Host is missing in appsettings.json.");

            try
            {
                using var client = new SmtpClient(_emailSettings.Host, _emailSettings.Port)
                {
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password),
                    EnableSsl = _emailSettings.EnableSsl,
                    Timeout = 5000 // Fast timeout for test
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.FromAddress, _emailSettings.FromName),
                    Subject = "Boutique SMTP Diagnostic Test",
                    Body = "If you can see this, your heritage dispatch messengers are fully operational.",
                    IsBodyHtml = false
                };
                mailMessage.To.Add(_emailSettings.FromAddress); // Send to self

                await client.SendMailAsync(mailMessage);
                return (true, "Success! SMTP Handshake completed and test email dispatched.");
            }
            catch (Exception ex)
            {
                return (false, $"TECHNICAL ERROR: {ex.Message} (Check Port 587 in SmarterASP Control Panel)");
            }
        }
    }
}
