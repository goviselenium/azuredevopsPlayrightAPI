using AutomationFramework.AzureDevOps;
using AutomationFramework.Pages;
using NUnit.Framework;

namespace AutomationFramework.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        [AzureTestCase(testCaseId: 12345, testPointId: 300)]
        public void TC12345_Login_With_Valid_User_Should_Pass()
        {
            driver.Navigate().GoToUrl("https://your-application-url.com");
            var loginPage = new LoginPage(driver);
            loginPage.Login("admin", "password");
            Assert.That(driver.Title, Does.Contain("Home"));
        }
    }
}
