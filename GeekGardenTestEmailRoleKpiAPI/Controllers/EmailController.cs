using GeekGardenTestEmailRoleKpiAPI.Data;
using GeekGardenTestEmailRoleKpiAPI.Model;
using GeekGardenTestEmailRoleKpiAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeekGardenTestEmailRoleKpiAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly EmailService _emailService;
        private readonly AppDbContext _context;

        public EmailController(EmailService emailService, AppDbContext context)
        {
            _emailService = emailService;
            _context = context;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] EmailLogModel req)
        {
            await _emailService.SendEmailAsync(req.Recipient, req.Subject, req.Body);
            return Ok(new { message = "Email sent successfully" });
        }

        [HttpGet("history")]
        public IActionResult GetHistory()
        {
            var logs = _context.EmailLogs.OrderByDescending(e => e.SentAt).ToList();
            return Ok(logs);
        }
    }
}
