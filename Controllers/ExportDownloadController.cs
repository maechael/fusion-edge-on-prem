using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BlazorDesktopApp.Services;

namespace BlazorDesktopApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExportDownloadController : ControllerBase
    {
        private readonly ExportDownload _exportDownload;

        public ExportDownloadController(ExportDownload exportDownload)
        {
            _exportDownload = exportDownload;
        }

        /// <summary>
        /// Publishes a Primavera project immediately by exporting and downloading its XER file.
        /// </summary>
        /// <param name="projectId">The project ID to publish</param>
        [HttpPost("publish")]
        public async Task<IActionResult> PublishNow([FromBody] PublishRequest request)
        {
            if (request.ProjectId <= 0)
                return BadRequest(new { success = false, message = "Invalid project ID." });

            var result = await _exportDownload.PublishNowAsync(request.ProjectId, request.Email, request.Password);

            return Ok(result);
        }
    }

    public class PublishRequest
    {
        public int ProjectId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

