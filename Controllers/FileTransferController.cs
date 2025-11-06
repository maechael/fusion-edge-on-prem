using BlazorDesktopApp.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BlazorDesktopApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileTransferController : ControllerBase
    {
        private readonly FileTransferService _fileTransferService;

        public FileTransferController(FileTransferService fileTransferService)
        {
            _fileTransferService = fileTransferService;
        }

        [HttpPost("copy-latest-xer")]
        public async Task<IActionResult> CopyLatestXerFile()
        {
            var result = await _fileTransferService.CopyLatestXerFileAsync();
            return Ok(result);
        }


    }
}
