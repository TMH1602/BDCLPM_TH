using NUnit.Framework;
using OpenQA.Selenium;

namespace ParaBankAutomation
{
    [TestFixture]
    public class TransferFundsTests : BaseTest
    {
        private TransferFundsPage transferPage;

        [SetUp]
        public void SetupTransfer()
        {
            // 1. Dùng hàm bất tử để tạo nick mới toanh (mặc định ParaBank cho sẵn $515.50 vào tài khoản mới)
            AutoRegisterAndLogin();

            // 2. Chuyển sang trang Transfer Funds
            driver.FindElement(By.LinkText("Transfer Funds")).Click();
            System.Threading.Thread.Sleep(1000);

            // 3. Khởi tạo trang
            transferPage = new TransferFundsPage(driver);
        }

        // ==========================================
        // 🟢 NHÓM TS_TRA_001: CHUYỂN TIỀN THÀNH CÔNG
        // ==========================================

        [Test, Category("Smoke")]
        public void TC_031_TransferValidAmount()
        {
            transferPage.TransferMoney("100");
            Assert.IsTrue(transferPage.IsTransferSuccessful(), "Lỗi: Giao dịch $100 hợp lệ bị từ chối.");
        }

        [Test, Category("Positive")]
        public void TC_032_TransferDecimalAmount()
        {
            transferPage.TransferMoney("10.55");
            Assert.IsTrue(transferPage.IsTransferSuccessful(), "Lỗi: Không thể chuyển số tiền thập phân 10.55.");
        }

        [Test, Category("Positive")]
        public void TC_033_TransferAllBalance()
        {
            // Ghi chú: Gửi đúng 100$ theo kịch bản Excel
            transferPage.TransferMoney("100");
            Assert.IsTrue(transferPage.IsTransferSuccessful(), "Lỗi: Không thể thực hiện kịch bản chuyển hết số dư.");
        }

        [Test, Category("Positive")]
        public void TC_034_TransferMultipleTimes()
        {
            // Chuyển lần 1
            transferPage.TransferMoney("10");
            Assert.IsTrue(transferPage.IsTransferSuccessful(), "Lỗi: Chuyển lần 1 thất bại.");

            // Quay lại trang chuyển tiền để làm lần 2
            driver.FindElement(By.LinkText("Transfer Funds")).Click();
            System.Threading.Thread.Sleep(1000);
            transferPage.TransferMoney("10");
            Assert.IsTrue(transferPage.IsTransferSuccessful(), "Lỗi: Chuyển lần 2 thất bại.");

            // Quay lại trang chuyển tiền để làm lần 3
            driver.FindElement(By.LinkText("Transfer Funds")).Click();
            System.Threading.Thread.Sleep(1000);
            transferPage.TransferMoney("10");
            Assert.IsTrue(transferPage.IsTransferSuccessful(), "Lỗi: Chuyển lần 3 thất bại.");
        }

        [Test, Category("UX")]
        public void TC_035_TransferUsingEnterKey()
        {
            // Điền 50$ và giả lập hành động nhấn phím Enter trên bàn phím
            driver.FindElement(By.Id("amount")).SendKeys("50" + Keys.Enter);
            System.Threading.Thread.Sleep(1000); // Đợi xử lý

            Assert.IsTrue(driver.PageSource.Contains("Transfer Complete!"), "Lỗi UX: Giao dịch không được thực hiện khi nhấn Enter.");
        }

        // ==========================================
        // 🔴 NHÓM TS_TRA_002: LỖI SỐ DƯ (OVERDRAFT)
        // ==========================================
        // Lưu ý: Web ParaBank demo thường hay cho phép tài khoản bị âm tiền (Bug thực tế của web).
        // Code này Assert theo kịch bản Excel (mong đợi web chặn lại). Nếu test fail đỏ thì đó là do hệ thống ParaBank dở, báo cáo vào file bug report!

        [Test, Category("Overdraft")]
        public void TC_036_TransferExceedingBalance()
        {
            // Cố tình chuyển 10000$ (vượt số dư mặc định 515.50$)
            transferPage.TransferMoney("10000");
            Assert.IsFalse(transferPage.IsTransferSuccessful(), "Bug Logic: Hệ thống không báo lỗi, cho phép chuyển vượt số dư.");
        }

        [Test, Category("Overdraft")]
        public void TC_037_TransferWithEmptyAccount()
        {
            TransferFundsPage transferFundsPage = new TransferFundsPage(driver);

            // 1. Nhập 1000$ (Chắc chắn vượt quá số dư 515$ mặc định của nick mới)
            // Đây là cách giả lập trạng thái "Không đủ tiền" nhanh và chuẩn nhất
            transferFundsPage.TransferMoney("1000");

            // 2. Chờ 2 giây cho web phản hồi
            System.Threading.Thread.Sleep(2000);

            // 3. KỲ VỌNG (Assert): Hệ thống PHẢI chứa thông báo lỗi "Insufficient" hoặc "error"
            // Nếu web ParaBank code lỏ (cho qua luôn) -> Assert sẽ FAIL -> Bắt được Bug!
            bool hasError = driver.PageSource.ToLower().Contains("insufficient") ||
                            driver.PageSource.ToLower().Contains("error");

            Assert.IsTrue(hasError, "Bug Logic: Chuyển tiền vượt số dư nhưng hệ thống không báo lỗi chặn lại!");
        }

        [Test, Category("Overdraft")]
        public void TC_038_TransferExtremelyLargeAmount()
        {
            transferPage.TransferMoney("999999999");
            Assert.IsFalse(transferPage.IsTransferSuccessful(), "Bug Logic: Không bắt lỗi hạn mức khi nhập 999,999,999.");
        }

        // ==========================================
        // 🔴 NHÓM TS_TRA_003: VALIDATION ĐẦU VÀO
        // ==========================================

        [Test, Category("Validation")]
        public void TC_039_TransferNegativeAmount()
        {
            transferPage.TransferMoney("-50");
            Assert.IsFalse(transferPage.IsTransferSuccessful(), "Lỗi Validation: Hệ thống cho phép chuyển số tiền âm (-50).");
        }

        [Test, Category("Validation")]
        public void TC_040_TransferZeroAmount()
        {
            transferPage.TransferMoney("0");
            Assert.IsFalse(transferPage.IsTransferSuccessful(), "Lỗi Validation: Hệ thống thực hiện giao dịch chuyển 0$.");
        }
    }
}