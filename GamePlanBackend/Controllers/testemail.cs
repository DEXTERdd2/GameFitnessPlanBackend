using Microsoft.AspNetCore.Mvc;
using GamePlanBackend.Domain.Interference.IEmailService;

namespace GamePlanBackend.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class EmailTestController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailTestController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpGet("send-test-email")]
        public async Task<IActionResult> SendTestEmail()
        {
            await _emailService.SendEmailAsync("fahadmalik3063@gmail.com", "SMTP Test", "If you get this, MailerSend SMTP works ✅");
            return Ok("Test email sent!");
        }
    }

}
