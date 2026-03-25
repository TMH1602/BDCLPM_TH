using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using System;
using System.IO;

namespace ParaBankAutomation
{
    public class BaseTest
    {
        protected IWebDriver driver;
        private DriverFactory driverFactory;

        protected const string PARABANK_URL = "https://parabank.parasoft.com/parabank/index.htm";

        [SetUp]
        public void SetUp()
        {
            driverFactory = new DriverFactory();
            driver = driverFactory.InitDriver();
            driver.Navigate().GoToUrl(PARABANK_URL);
        }

        // =========================================================
        // 🟢 HÀM 1: (ĐĂNG KÝ XONG Ở LẠI TRONG NHÀ)
        // =========================================================
        protected void AutoRegisterAndLogin()
        {
            string uniqueUsername = "minhhoang_" + DateTime.Now.ToString("HHmmss");
            string password = "password123";

            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/register.htm");

            driver.FindElement(By.Id("customer.firstName")).SendKeys("Minh");
            driver.FindElement(By.Id("customer.lastName")).SendKeys("Hoang");
            driver.FindElement(By.Id("customer.address.street")).SendKeys("HUFLIT");
            driver.FindElement(By.Id("customer.address.city")).SendKeys("HCM");
            driver.FindElement(By.Id("customer.address.state")).SendKeys("HCM");
            driver.FindElement(By.Id("customer.address.zipCode")).SendKeys("700000");
            driver.FindElement(By.Id("customer.phoneNumber")).SendKeys("0123456789");
            driver.FindElement(By.Id("customer.ssn")).SendKeys("114321");

            driver.FindElement(By.Id("customer.username")).SendKeys(uniqueUsername);
            driver.FindElement(By.Id("customer.password")).SendKeys(password);
            driver.FindElement(By.Id("repeatedPassword")).SendKeys(password);

            driver.FindElement(By.XPath("//input[@value='Register']")).Click();
            System.Threading.Thread.Sleep(2000);
        }

        // =========================================================
        // 🔴 HÀM 2: (ĐĂNG KÝ XONG ĐĂNG XUẤT RA NGOÀI LIỀN)
        // =========================================================
        protected string AutoRegisterAndLogOut()
        {
            string uniqueUsername = "minhhoang_" + DateTime.Now.ToString("HHmmss");
            string password = "password123";

            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/register.htm");

            driver.FindElement(By.Id("customer.firstName")).SendKeys("Minh");
            driver.FindElement(By.Id("customer.lastName")).SendKeys("Hoang");
            driver.FindElement(By.Id("customer.address.street")).SendKeys("HUFLIT");
            driver.FindElement(By.Id("customer.address.city")).SendKeys("HCM");
            driver.FindElement(By.Id("customer.address.state")).SendKeys("HCM");
            driver.FindElement(By.Id("customer.address.zipCode")).SendKeys("700000");
            driver.FindElement(By.Id("customer.phoneNumber")).SendKeys("0123456789");
            driver.FindElement(By.Id("customer.ssn")).SendKeys("114321");
            driver.FindElement(By.Id("customer.username")).SendKeys(uniqueUsername);
            driver.FindElement(By.Id("customer.password")).SendKeys(password);
            driver.FindElement(By.Id("repeatedPassword")).SendKeys(password);

            driver.FindElement(By.XPath("//input[@value='Register']")).Click();
            System.Threading.Thread.Sleep(2000);

            // Đăng xuất ngay lập tức
            driver.FindElement(By.LinkText("Log Out")).Click();
            System.Threading.Thread.Sleep(1000);

            // Trả về cái tên nick để lát mang đi test đăng nhập
            return uniqueUsername;
        }
        // =========================================================

        [TearDown]
        public void TearDown()
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                string screenshotFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");
                if (!Directory.Exists(screenshotFolder))
                {
                    Directory.CreateDirectory(screenshotFolder);
                }

                string testName = TestContext.CurrentContext.Test.Name;
                string dateStr = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string screenshotName = $"{testName}_{dateStr}.png";
                string screenshotPath = Path.Combine(screenshotFolder, screenshotName);

                Screenshot ss = ((ITakesScreenshot)driver).GetScreenshot();
                ss.SaveAsFile(screenshotPath, ScreenshotImageFormat.Png);
                Console.WriteLine("ĐÃ CHỤP MÀN HÌNH KHI FAIL TẠI: " + screenshotPath);
            }

            if (driver != null)
            {
                driverFactory.CloseDriver();
                driver.Dispose();
            }
        }
    }
}