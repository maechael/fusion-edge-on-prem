using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using BlazorDesktopApp.Data;
using Microsoft.Extensions.Configuration;
using BlazorDesktopApp.Models;

namespace BlazorDesktopApp.Services
{
    public class ScheduledPublishService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ScheduledPublishService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public ScheduledPublishService(
            IServiceScopeFactory scopeFactory,
            ILogger<ScheduledPublishService> logger,
            IHttpClientFactory httpClientFactory,
            IConfiguration config)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        public async Task RunScheduledPublishAsync()
        {
            _logger.LogInformation("Manual Scheduled Publish triggered.");

            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

            DateTime now = DateTime.Now;
            DateTime past30Mins = now.AddMinutes(-30);
            var activeSchedules = dbContext.PublishSchedules.Where(s => s.IsActive).ToList();

            foreach (var schedule in activeSchedules)
            {
                bool shouldRun = false;

                switch (schedule.ScheduleType)
                {
                    case "Daily":
                        if (schedule.LastRun == null || schedule.LastRun.Value.Date < now.Date)
                        {
                            var scheduledToday = new DateTime(now.Year, now.Month, now.Day,
                                schedule.ScheduledTime.Hour, schedule.ScheduledTime.Minute, 0);

                            if (scheduledToday >= past30Mins && scheduledToday <= now)
                                shouldRun = true;
                        }
                        break;

                    case "Weekly":
                        if (schedule.ScheduledDay == now.DayOfWeek &&
                        (schedule.LastRun == null || schedule.LastRun.Value.Date < now.Date))
                        {
                            var scheduledThisWeek = new DateTime(now.Year, now.Month, now.Day,
                                schedule.ScheduledTime.Hour, schedule.ScheduledTime.Minute, 0);

                            if (scheduledThisWeek >= past30Mins && scheduledThisWeek <= now)
                                shouldRun = true;
                        }
                        break;

                    case "Custom":
                        if (schedule.CustomDays != null && schedule.CustomDays.Contains(now.DayOfWeek))
                        {
                            if (schedule.LastRun == null || schedule.LastRun.Value.Date < now.Date)
                            {
                                var scheduledTimeToday = new DateTime(now.Year, now.Month, now.Day,
                                    schedule.ScheduledTime.Hour, schedule.ScheduledTime.Minute, 0);

                                if (scheduledTimeToday >= past30Mins && scheduledTimeToday <= now)
                                    shouldRun = true;
                            }
                        }
                        break;
                }

                if (shouldRun)
                {
                    try
                    {
                        var client = _httpClientFactory.CreateClient();

                        // Step 1: Trigger file transfer API
                        var response = await client.PostAsync("https://localhost:5001/api/FileTransfer/copy-latest-xer", null);

                        if (response.IsSuccessStatusCode)
                        {
                            _logger.LogInformation($"Published successfully for Schedule ID {schedule.Id}");
                            schedule.LastRun = now;

                            // Step 2: Send email notification
                            var emailRequest = new
                            {
                                ToEmail = _config["ToEmail"],
                                Subject = "New Schedule Uploaded - Action Required",
                                HtmlContent = $@"<!DOCTYPE html>
                        <html lang='en'>
                        <head>
                          <meta charset='UTF-8'>
                          <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                          <title>New Schedule Uploaded</title>
                        </head>
                        <body style='margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif;color:#333;'>
                          <div style='max-width:700px;margin:40px auto;background:#fff;border-radius:6px;overflow:hidden;box-shadow:0 2px 6px rgba(0,0,0,0.1);'>

                            <!-- Header -->
                            <div style='text-align:center;padding:20px 0;background:#fff;'>
                              <img src='https://i.imgur.com/137bpAi.png' alt='Fusion Edge' style='height:150px;'/>
                            </div>

                            <div style='background:#000;color:#fff;text-align:center;padding:15px;font-size:18px;font-weight:bold;'>
                              New Schedule (A.test) Uploaded – Action Required
                            </div>

                            <div style='padding:25px;'>
                              <p style='font-size:14px;line-height:1.5;'>
                                A new schedule <strong>A.test</strong> has been successfully uploaded to:
                              </p>

                              <table border='1' cellspacing='0' cellpadding='10' style='border-collapse:collapse;width:100%;font-size:14px;'>
                                <tr style='background:#f9f9f9;'>
                                  <td style='width:40%;font-weight:bold;'>New Schedules Folder</td>
                                  <td><a href='https://opc-schedule-uploads/A.test' style='color:#007BFF;text-decoration:none;'>OPC Schedule Uploads/A.test</a></td>
                                </tr>
                                <tr>
                                  <td style='font-weight:bold;'>Upload Time</td>
                                  <td>{DateTime.Now:MMM dd, yyyy hh:mm tt}</td>
                                </tr>
                                <tr style='background:#f9f9f9;'>
                                  <td style='font-weight:bold;'>Upload By</td>
                                  <td>System</td>
                                </tr>
                                <tr>
                                  <td style='font-weight:bold;'>Status</td>
                                  <td><span style='background:#0d6efd;color:#fff;font-size:12px;padding:3px 8px;border-radius:10px;'>Not Published</span></td>
                                </tr>
                              </table>

                              <p style='font-size:14px;margin-top:20px;'>
                                <strong>Important:</strong> This schedule has not been published yet.
                                You must publish it in <strong>Schedule</strong> before it becomes available.
                              </p>

                              <p style='font-size:12px;color:#666;margin-top:15px;'>
                                This is an automated notification — please do not reply.
                              </p>
                            </div>

                            <div style='text-align:center;padding:10px 0;color:#999;font-size:12px;background:#f4f4f4;'>
                              © 2025. All rights reserved.
                            </div>

                          </div>
                        </body>
                        </html>"""
                            };

                            var emailResponse = await client.PostAsJsonAsync("https://localhost:5001/api/Email/send", emailRequest);

                            if (emailResponse.IsSuccessStatusCode)
                                _logger.LogInformation($"Email sent successfully for Schedule ID {schedule.Id}");
                            else
                                _logger.LogError($"Email sending failed for Schedule ID {schedule.Id}: {emailResponse.StatusCode}");
                        }
                        else
                        {
                            _logger.LogError($"Failed to publish ID {schedule.Id} — {response.StatusCode}");
                        }

                        await dbContext.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Error publishing schedule ID {schedule.Id}: {ex.Message}");
                    }
                }
            }
        }

        public async Task SaveOrUpdateScheduleAsync(PublishSchedule schedule)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

            // Check if it already exists (by ID)
            var existing = dbContext.PublishSchedules.FirstOrDefault(s => s.Id == schedule.Id);

            if (existing == null)
            {
                // Add new schedule
                dbContext.PublishSchedules.Add(schedule);
            }
            else
            {
                // Update existing schedule
                existing.IsActive = schedule.IsActive;
                existing.ScheduleType = schedule.ScheduleType;
                existing.ScheduledTime = schedule.ScheduledTime;
                existing.ScheduledDay = schedule.ScheduledDay;
                existing.CustomDays = schedule.CustomDays ?? new List<DayOfWeek>();
                existing.LastRun = schedule.LastRun;
            }

            await dbContext.SaveChangesAsync();
        }

    }
}
