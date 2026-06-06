using System;
using System.IO;
using NUnit.Framework;
using OpenQA.Selenium;

namespace AutomationFramework.Utilities
{
    public static class ScreenshotHelper
    {
        public static string CaptureScreenshot(IWebDriver driver, string testName)
        {
            var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            string folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
            Directory.CreateDirectory(folder);
            string filePath = Path.Combine(folder, $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            screenshot.SaveAsFile(filePath, ScreenshotImageFormat.Png);
            return filePath;
        }
    }
}
