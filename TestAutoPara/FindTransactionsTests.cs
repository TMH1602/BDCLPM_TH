using NUnit.Framework;
using OpenQA.Selenium;

namespace ParaBankAutomation
{
    [TestFixture]
    public class FindTransactionsTests : BaseTest
    {
        private LoginPage loginPage;
        private FindTransactionsPage findTransPage;

        [SetUp]
        public void SetupFindTransModule()
        {
            loginPage = new LoginPage(driver);
            loginPage.LoginAs("hoang114321", "123456");
            driver.FindElement(By.LinkText("Find Transactions")).Click();
            findTransPage = new FindTransactionsPage(driver);
        }

        [Test, Category("Smoke")]
        public void TC_091_FindById_Valid()
        {
            // Theo Excel: Tìm theo ID
            findTransPage.FindById("12345");
            Assert.IsTrue(findTransPage.IsResultDisplayed(), "Lỗi: Không hiển thị kết quả cho ID hợp lệ.");
        }

        [Test, Category("Validation")]
        public void TC_092_FindById_WithSpaces()
        {
            // Theo Excel: ID có khoảng trắng
            findTransPage.FindById("  12345  ");
            Assert.IsTrue(findTransPage.IsResultDisplayed(), "Bug UI: Hệ thống không tự động trim khoảng trắng.");
        }

        [Test, Category("Validation")]
        public void TC_093_FindById_EmptyField()
        {
            // Theo Excel: Tìm ID bằng rỗng
            findTransPage.FindById("");
            Assert.AreNotEqual("", findTransPage.GetErrorMessage(), "Lỗi Validation: Không báo lỗi khi bỏ trống ô ID.");
        }

        [Test, Category("Performance")]
        public void TC_094_FindById_MultipleClicks()
        {
            // Theo Excel: Nút Find nhiều lần
            findTransPage.SpamFindById("12345", 3);
            Assert.IsTrue(findTransPage.IsResultDisplayed(), "Bug UX: Hệ thống crash khi click nút Find nhiều lần.");
        }

        [Test, Category("Validation")]
        public void TC_095_FindById_Alphabetic()
        {
            findTransPage.FindById("ABC");
            Assert.AreEqual("An internal error has occurred and has been logged.", findTransPage.GetErrorMessage(), "Phát hiện Bug: Không chặn ký tự chữ cái.");
        }

        [Test, Category("Validation")]
        public void TC_096_FindByDate_Valid()
        {
            findTransPage.FindByDate("12-01-2023");
            Assert.IsTrue(findTransPage.IsResultDisplayed(), "Lỗi: Không thể tìm kiếm theo Date.");
        }

        [Test, Category("Validation")]
        public void TC_097_FindByDate_InvalidFormat()
        {
            findTransPage.FindByDate("2023/12/01");
            Assert.IsTrue(findTransPage.GetErrorMessage().Contains("error"), "Bug Logic: Không bắt lỗi định dạng ngày sai.");
        }

        [Test, Category("Validation")]
        public void TC_098_FindByAmount_Valid()
        {
            findTransPage.FindByAmount("100");
            Assert.IsTrue(findTransPage.IsResultDisplayed(), "Lỗi: Không tìm được giao dịch theo số tiền hợp lệ.");
        }

        [Test, Category("Logic")]
        public void TC_099_FindByAmount_Negative()
        {
            findTransPage.FindByAmount("-50");
            Assert.AreNotEqual("", findTransPage.GetErrorMessage(), "Bug Logic: Không báo lỗi khi tìm kiếm số tiền âm.");
        }

        [Test, Category("Security")]
        public void TC_100_DirectUrlAccessWithoutLogin()
        {
            loginPage.ClickLogout();
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/findtrans.htm");
            Assert.IsTrue(driver.Url.Contains("index.htm"), "Lỗi Bảo Mật: Truy cập trang Tìm kiếm khi chưa đăng nhập.");
        }
    }
}