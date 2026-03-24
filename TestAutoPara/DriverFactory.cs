using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace ParaBankAutomation
{
    public class DriverFactory
    {
        private IWebDriver driver;

        public IWebDriver InitDriver()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("start-maximized");
            options.AddArgument("disable-infobars");

            driver = new ChromeDriver(options);

            // Cài đặt Implicit Wait
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            return driver;
        }

        public void CloseDriver()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}