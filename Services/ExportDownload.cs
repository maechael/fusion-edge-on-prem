using BlazorDesktopApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace BlazorDesktopApp.Services
{
    public class ExportDownload
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ExportDownload> _logger;
        private readonly string? _serverUrl;
        private readonly PrimaveraAuthService _primaveraAuth;
        private readonly DatabaseContext _context;
        private readonly IConfiguration _configuration;

        public ExportDownload(HttpClient httpClient, ILogger<ExportDownload> logger, IConfiguration configuration, PrimaveraAuthService primaveraAuth)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
            _primaveraAuth = primaveraAuth;
            _serverUrl = Environment.GetEnvironmentVariable("PRIMAVERA_API_URL")
                     ?? _configuration["PRIMAVERA_API_URL"];
        }

        public async Task<object> PublishNowAsync(int projectId, string email, string password)
        {
            var accessToken = await _primaveraAuth.GetAccessTokenAsync(email, password);
            if (string.IsNullOrEmpty(accessToken))
            {
                return new { success = false, message = "Unable to retrieve access token." };
            }

            var projectData = await GetProjectByIdAsync(projectId, accessToken);

            var exportResponse = await ExportP6XERProjectAndDownloadAsync(projectData, accessToken);

            if (exportResponse.Success)
            {
                return new
                {
                    success = true,
                    message = $"{projectData.ProjectName} Published Successfully"
                };
            }
            else
            {
                return exportResponse;
            }
        }

        private async Task<ProjectData?> GetProjectByIdAsync(int projectId, string accessToken)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{_serverUrl}/api/restapi/project/{projectId}");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.Add("select", "updateDate,projectId,projectCode,projectName,workspaceCode");

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<ProjectData>();

            return null;
        }

        private async Task<(bool Success, string Message)> ExportP6XERProjectAndDownloadAsync(ProjectData projectData, string accessToken)
        {
            var payload = new
            {
                exportCompressedFile = false,
                workspaceCode = projectData.WorkspaceCode,
                projectsInfo = new[]
                {
                    new {
                        projectCode = projectData.ProjectCode,
                        projectId = projectData.ProjectId,
                        projectName = projectData.ProjectName
                    }
                }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"{_serverUrl}/api/restapi/action/exportP6xer");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            request.Content = JsonContent.Create(payload);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"Failed to start export for project {projectData.ProjectId}");
                return (false, "Export request failed");
            }

            var data = await response.Content.ReadFromJsonAsync<JsonElement>();
            if (!data.TryGetProperty("jobId", out var jobIdProp))
                return (false, "No jobId returned from export");

            string? jobId = jobIdProp.ValueKind == JsonValueKind.String
                        ? jobIdProp.GetString()
                        : jobIdProp.GetRawText();

            _logger.LogInformation($"Export job started for {projectData.ProjectId} with jobId: {jobId}");


            var downloadResult = await DownloadXERFileAsync(jobId, projectData.ProjectName, accessToken);
            return downloadResult;

        }
        
        // Poll job status
        //    for (int i = 0; i < 20; i++)
        //    {
        //        await Task.Delay(5000);
        //        //var statusResp = await _httpClient.GetAsync($"{_serverUrl}/api/restapi/action/jobStatus/{jobId}");
        //        //if (!statusResp.IsSuccessStatusCode) continue;

        //var status = await statusResp.Content.ReadFromJsonAsync<JsonElement>();
        //        if (status.TryGetProperty("jobStatus", out var statusVal))
        //        {
        //            var state = statusVal.GetString();
        //_logger.LogInformation($"Job {jobId} status: {state}");
        //            if (state == "COMPLETED")
        //            {
        //                var downloadResult = await DownloadXERFileAsync(jobId, projectData.ProjectName, accessToken);
        //                return downloadResult;
        //            }
        //            if (state == "FAILED" || state == "CANCELLED")
        //                return (false, $"Export job {jobId} {state}");
        //        }
        //    }

        //    return (false, "Export job did not complete within retry limit");
        //}

        private async Task<(bool Success, string Message)> DownloadXERFileAsync(string jobId, string projectName, string accessToken)
        {
            try
            {
                var statusResponse = false;
                var request = new HttpRequestMessage(HttpMethod.Get, $"{_serverUrl}/api/restapi/action/download/job/{jobId}?doEncode=false");
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/xml"));

                var response = await _httpClient.SendAsync(request);
                statusResponse = !response.IsSuccessStatusCode ? false : true;
                if (statusResponse)
                    return (false, "Download failed");

                var fileContent = await response.Content.ReadAsByteArrayAsync();
                var filePath = Path.Combine("wwwroot/storage", $"{projectName}.xer");
                await File.WriteAllBytesAsync(filePath, fileContent);

                _logger.LogInformation($"File saved to {filePath}");

                return (true, "File downloaded successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Download failed");
                return (false, $"Download failed: {ex.Message}");
            }
        }
    }

        public class ProjectData
    {
        public int ProjectId { get; set; }
        public string ProjectCode { get; set; }
        public string ProjectName { get; set; }
        public string WorkspaceCode { get; set; }
    }
}

