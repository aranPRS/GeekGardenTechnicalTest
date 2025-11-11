using GeekGardenTestEmailRoleKpiAPI.Data;
using GeekGardenTestEmailRoleKpiAPI.Model;
using System.Net;
using System.Net.Mail;

namespace GeekGardenTestEmailRoleKpiAPI.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;

        public EmailService(IConfiguration config, AppDbContext context)
        {
            _config = config;
            _context = context;
        }

        public async Task<bool> SendEmailAsync(string recipient, string subject, string body)
        {
            try
            {
                var smtpSettings = _config.GetSection("SmtpSettings");
                using var client = new SmtpClient(smtpSettings["Host"])
                {
                    Port = int.Parse(smtpSettings["Port"]),
                    Credentials = new NetworkCredential(smtpSettings["Username"], smtpSettings["Password"]),
                    EnableSsl = bool.Parse(smtpSettings["EnableSsl"])
                };

                using var mail = new MailMessage
                {
                    From = new MailAddress(smtpSettings["Username"]),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mail.To.Add(recipient);

                await client.SendMailAsync(mail);

                _context.EmailLogs.Add(new EmailLogModel
                {
                    Recipient = recipient,
                    Subject = subject,
                    Body = body,
                    SentAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
