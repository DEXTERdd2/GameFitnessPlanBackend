using System.Net.Mail;
using System.Net;
using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Domain.Interference.IEmailService;
using Microsoft.Extensions.Options;

namespace GamePlanBackend.Infrastructure.EmailSettings
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }

        public async Task<ResponseModel> SendEmailAsync(string to, string subject, string htmlBody)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(to))
                    return ResponseData.NotSuccessResponse("Recipient email is missing.");

                using var client = new SmtpClient(_settings.SmtpServer, _settings.Port)
                {
                    Credentials = new NetworkCredential(_settings.SenderEmail, _settings.Password),
                    EnableSsl = true
                };

                var message = new MailMessage
                {
                    From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };

                message.To.Add(to);

                await client.SendMailAsync(message); 

                return ResponseData.SaveResponse("Email sent successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to send email", ex.Message);
            }
        }


    }
}
