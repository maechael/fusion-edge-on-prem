using Microsoft.AspNetCore.Mvc;
using BlazorDesktopApp.Services;

namespace BlazorDesktopApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly EmailService _emailService;

        public EmailController(EmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] EmailRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ToEmail) ||
                string.IsNullOrWhiteSpace(request.Subject) ||
                string.IsNullOrWhiteSpace(request.HtmlContent))
            {
                return BadRequest("Email, subject, and message are required.");
            }

            var result = await _emailService.SendEmailAsync(request.ToEmail, request.Subject, request.HtmlContent);

            if (result)
                return Ok(new { success = true, message = "Email sent successfully." });
            else
                return StatusCode(500, new { success = false, message = "Failed to send email." });
        }
    }

    public class EmailRequest
    {
        public string ToEmail { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string HtmlContent { get; set; } = string.Empty;
    }
}
