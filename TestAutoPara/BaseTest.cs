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

        [TearDown]
        public void TearDown()
        {
            // === 🟢 BẮT ĐẦU LOGIC CHỤP MÀN HÌNH KHI FAIL ===

            // 1. Kiểm tra xem Test Case vừa chạy có bị Fail (Lỗi) không
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                // 2. Tạo folder Screenshots trong thư mục đầu ra (bin/Debug)
                string screenshotFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");
                if (!Directory.Exists(screenshotFolder))
                {
                    Directory.CreateDirectory(screenshotFolder);
                }

                // 3. Đặt tên file hình: [Tên_Test_Case]_[Ngày_Giờ].png để không bị trùng
                string testName = TestContext.CurrentContext.Test.Name;
                string dateStr = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string screenshotName = $"{testName}_{dateStr}.png";
                string screenshotPath = Path.Combine(screenshotFolder, screenshotName);

                // 4. Lệnh cho Selenium thực hiện chụp ảnh
                Screenshot ss = ((ITakesScreenshot)driver).GetScreenshot();

                // 5. Lưu file hình xuống đĩa
                ss.SaveAsFile(screenshotPath, ScreenshotImageFormat.Png);

                // 6. Ghi chú vào bảng kết quả test để thầy cô biết hình nằm ở đâu
                Console.WriteLine("ĐÃ CHỤP MÀN HÌNH KHI FAIL TẠI: " + screenshotPath);

                driverFactory.CloseDriver();
                driver?.Dispose();
            }

            // === 🔴 KẾT THÚC LOGIC CHỤP MÀN HÌNH ===

            // Cuối cùng mới đóng trình duyệt
            driverFactory.CloseDriver();
        }
    }
}