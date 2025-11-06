using BlazorDesktopApp.Models;
using BlazorDesktopApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlazorDesktopApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleController : ControllerBase
    {
        private readonly ScheduledPublishService _scheduleService;

        public ScheduleController(ScheduledPublishService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveSchedule([FromBody] PublishSchedule schedule)
        {
            await _scheduleService.SaveOrUpdateScheduleAsync(schedule);
            return Ok(new { message = "Schedule saved successfully" });
        }

        [HttpPost("runSchedule")]
        public async Task<IActionResult> RunScheduledPublish()
        {
            await _scheduleService.RunScheduledPublishAsync();
            return Ok(new { success = true, message = "Manual scheduled publish triggered successfully." });
        }
    }
}
