using AutomationFramework.AzureDevOps;
using AutomationFramework.Utilities;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AutomationFramework.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;
        private readonly string organization = "your-organization";
        private readonly string project = "your-project";
        private readonly int planId = 10;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [TearDown]
        public async Task TearDown()
        {
            try
            {
                await UpdateAzureDevOpsResult();
            }
            finally
            {
                driver?.Quit();
            }
        }

        private async Task UpdateAzureDevOpsResult()
        {
            var method = GetType().GetMethod(TestContext.CurrentContext.Test.MethodName);
            var attr = method?.GetCustomAttributes(typeof(AzureTestCaseAttribute), false).FirstOrDefault() as AzureTestCaseAttribute;
            if (attr == null)
                return;

            string pat = Environment.GetEnvironmentVariable("AZURE_DEVOPS_PAT");
            if (string.IsNullOrWhiteSpace(pat))
                throw new Exception("AZURE_DEVOPS_PAT environment variable is missing.");

            var client = new AzureDevOpsClient(organization, project, pat, planId);
            await client.InitAsync();
            int runId = await client.CreateTestRunAsync(attr.TestPointId);
            int resultId = await client.GetResultIdAsync(runId);

            var status = TestContext.CurrentContext.Result.Outcome.Status;
            string errorMessage = TestContext.CurrentContext.Result.Message;
            string outcome = status switch
            {
                TestStatus.Passed => "Passed",
                TestStatus.Skipped => "NotExecuted",
                _ => "Failed"
            };

            await client.UpdateResultAsync(runId, resultId, outcome, errorMessage);

            if (outcome == "Failed")
            {
                string screenshotPath = ScreenshotHelper.CaptureScreenshot(driver, TestContext.CurrentContext.Test.Name);
                await client.AttachScreenshotAsync(runId, resultId, screenshotPath);
            }
        }
    }
}
