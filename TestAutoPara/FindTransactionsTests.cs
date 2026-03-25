using NUnit.Framework;
using OpenQA.Selenium;

namespace ParaBankAutomation
{
    [TestFixture]
    public class FindTransactionsTests : BaseTest
    {
        private FindTransactionsPage findTransPage;

        [SetUp]
        public void SetupFindTransModule()
        {
            // 1. Tạo nick thật và chui vào nhà
            AutoRegisterAndLogin();

            // 2. Chuyển sang đúng tab Find Transactions
            driver.FindElement(By.LinkText("Find Transactions")).Click();
            System.Threading.Thread.Sleep(1000); // Thở 1 nhịp đợi web load

            // 3. Khởi tạo form
            findTransPage = new FindTransactionsPage(driver);
        }

        // =======================================================
        // 🟢 TÌM KIẾM HỢP LỆ (ID, DATE, AMOUNT)
        // =======================================================

        [Test, Category("Smoke")]
        public void TC_091_FindById_Valid()
        {
            // Tìm ID đúng: 12345
            findTransPage.FindById("12345");
            Assert.IsTrue(findTransPage.IsResultDisplayed(), "Lỗi: Không hiển thị kết quả cho ID hợp lệ.");
        }

        [Test, Category("Validation")]
        public void TC_092_FindById_WithSpaces()
        {
            // ID có khoảng trắng 2 đầu
            findTransPage.FindById(" 12345 ");
            Assert.IsTrue(findTransPage.IsResultDisplayed(), "Bug UI: Hệ thống không tự động trim khoảng trắng.");
        }

        [Test, Category("Positive")]
        public void TC_096_FindByDate_Valid()
        {
            // Tìm theo ngày đúng
            findTransPage.FindByDate("11-03-2026");
            Assert.IsTrue(findTransPage.IsResultDisplayed(), "Lỗi: Không thể tìm kiếm theo Date.");
        }

        [Test, Category("Positive")]
        public void TC_105_FindByAmount_Valid()
        {
            // Tìm theo số tiền đúng: 50
            findTransPage.FindByAmount("50");
            Assert.IsTrue(findTransPage.IsResultDisplayed(), "Lỗi: Không tìm được giao dịch theo số tiền hợp lệ.");
        }

        // =======================================================
        // 🔴 TÌM KIẾM LỖI & VALIDATION
        // =======================================================

        [Test, Category("Logic")]
        public void TC_097_FindByDate_Future()
        {
            // Tìm ngày tương lai
            findTransPage.FindByDate("01-01-2099");
            // ParaBank thường trả về lỗi ngầm hoặc No transactions, kiểm tra xem nó có báo gì không
            Assert.IsTrue(driver.PageSource.Contains("error") || driver.PageSource.Contains("No transactions"), "Lỗi Logic: Không xử lý đúng khi tìm ngày tương lai.");
        }

        [Test, Category("Validation")]
        public void TC_108_FindById_NotFound()
        {
            // ID không tồn tại: 999999
            findTransPage.FindById("999999");
            Assert.IsTrue(driver.PageSource.Contains("No transactions"), "Lỗi Validation: Không hiển thị 'No transactions' khi ID không tồn tại.");
        }

        [Test, Category("Validation")]
        public void TC_109_Find_Empty()
        {
            // Bỏ trống ID
            findTransPage.FindById("");
            Assert.AreNotEqual("", findTransPage.GetErrorMessage(), "Lỗi Validation: Không báo lỗi khi bỏ trống ô ID.");
        }

        [Test, Category("Validation")]
        public void TC_111_FindByDate_InvalidFormat()
        {
            // Sai định dạng ngày: 32-13-2026
            findTransPage.FindByDate("32-13-2026");
            Assert.AreNotEqual("", findTransPage.GetErrorMessage(), "Bug Logic: Không bắt lỗi định dạng ngày sai.");
        }

        [Test, Category("Validation")]
        public void TC_112_FindById_Alphabetic()
        {
            // ID chứa chữ cái: abc12
            findTransPage.FindById("abc12");
            Assert.AreNotEqual("", findTransPage.GetErrorMessage(), "Lỗi Validation: Không chặn ký tự chữ cái trong ô ID.");
        }

        [Test, Category("Validation")]
        public void TC_113_FindByAmount_Negative()
        {
            // Số tiền âm: -50
            findTransPage.FindByAmount("-50");
            Assert.AreNotEqual("", findTransPage.GetErrorMessage(), "Bug Logic: Không báo lỗi khi tìm kiếm số tiền âm.");
        }
    }
}