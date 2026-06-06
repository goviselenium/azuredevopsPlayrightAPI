using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AutomationFramework.AzureDevOps
{
    public class AzureDevOpsClient
    {
        private readonly string _organization;
        private readonly string _project;
        private readonly string _pat;
        private readonly int _planId;
        private IAPIRequestContext _request;

        public AzureDevOpsClient(string organization, string project, string pat, int planId)
        {
            _organization = organization;
            _project = project;
            _pat = pat;
            _planId = planId;
        }

        public async Task InitAsync()
        {
            var playwright = await Playwright.CreateAsync();
            string token = Convert.ToBase64String(Encoding.ASCII.GetBytes($":{_pat}"));
            _request = await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = $"https://dev.azure.com/{_organization}/{_project}",
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Basic {token}",
                    ["Content-Type"] = "application/json"
                }
            });
        }

        public async Task<int> CreateTestRunAsync(int testPointId)
        {
            var body = new
            {
                name = $"Automation Run - {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
                plan = new { id = _planId },
                pointIds = new[] { testPointId },
                automated = true
            };

            var response = await _request.PostAsync("/_apis/test/runs?api-version=7.1", new APIRequestContextOptions { DataObject = body });
            string responseText = await response.TextAsync();
            if (!response.Ok)
                throw new Exception($"Create test run failed: {responseText}");
            using var doc = JsonDocument.Parse(responseText);
            return doc.RootElement.GetProperty("id").GetInt32();
        }

        public async Task<int> GetResultIdAsync(int runId)
        {
            var response = await _request.GetAsync($"/_apis/test/Runs/{runId}/results?api-version=7.1");
            string responseText = await response.TextAsync();
            if (!response.Ok)
                throw new Exception($"Get result failed: {responseText}");
            using var doc = JsonDocument.Parse(responseText);
            return doc.RootElement.GetProperty("value")[0].GetProperty("id").GetInt32();
        }

        public async Task UpdateResultAsync(int runId, int resultId, string outcome, string errorMessage)
        {
            var body = new[]
            {
                new
                {
                    id = resultId,
                    outcome = outcome,
                    state = "Completed",
                    errorMessage = errorMessage,
                    completedDate = DateTime.UtcNow
                }
            };

            var response = await _request.PatchAsync($"/_apis/test/Runs/{runId}/results?api-version=7.1", new APIRequestContextOptions { DataObject = body });
            string responseText = await response.TextAsync();
            if (!response.Ok)
                throw new Exception($"Update result failed: {responseText}");
        }

        public async Task AttachScreenshotAsync(int runId, int resultId, string screenshotPath)
        {
            byte[] bytes = await File.ReadAllBytesAsync(screenshotPath);
            var body = new
            {
                stream = Convert.ToBase64String(bytes),
                fileName = Path.GetFileName(screenshotPath),
                comment = "Failure screenshot from Selenium automation",
                attachmentType = "GeneralAttachment"
            };

            var response = await _request.PostAsync($"/_apis/test/Runs/{runId}/Results/{resultId}/attachments?api-version=7.1-preview.1", new APIRequestContextOptions { DataObject = body });
            string responseText = await response.TextAsync();
            if (!response.Ok)
                throw new Exception($"Attach screenshot failed: {responseText}");
        }
    }
}
