using NUnit.Framework;
using OpenQA.Selenium;

namespace ParaBankAutomation
{
    [TestFixture]
    public class TransferFundsTests : BaseTest
    {
        private LoginPage loginPage;
        private TransferFundsPage transferPage;

        [SetUp]
        public void SetupTransfer()
        {
            loginPage = new LoginPage(driver);
            loginPage.LoginAs("hoang114321", "123456");

            driver.FindElement(By.LinkText("Transfer Funds")).Click();
            transferPage = new TransferFundsPage(driver);
        }

        [Test, Category("Smoke")]
        public void TC_030_TransferValidAmount()
        {
            // Amount hợp lệ, From/To hợp lệ
            transferPage.TransferMoney("100");
            Assert.IsTrue(transferPage.IsTransferSuccessful(), "Lỗi: Không thể chuyển số tiền hợp lệ!");
        }

        [Test, Category("Validation")]
        public void TC_031_TransferAmountWithAlphabets()
        {
            // Amount là chữ
            transferPage.TransferMoney("abc");
            Assert.AreEqual("Please enter a valid amount.", transferPage.GetAmountErrorMessage(), "Lỗi: Hệ thống không chặn nhập chữ cái!");
        }

        [Test, Category("Validation")]
        public void TC_032_TransferAmountWithSpecialChars()
        {
            // Amount là ký tự đặc biệt
            transferPage.TransferMoney("@#$");
            Assert.AreEqual("Please enter a valid amount.", transferPage.GetAmountErrorMessage(), "Lỗi: Hệ thống không chặn ký tự đặc biệt!");
        }

        [Test, Category("Validation")]
        public void TC_033_TransferEmptyAmount()
        {
            // Amount trống
            transferPage.TransferMoney("");
            Assert.AreEqual("The amount cannot be empty.", transferPage.GetAmountErrorMessage(), "Lỗi: Không có thông báo khi bỏ trống số tiền!");
        }

        [Test, Category("Validation")]
        public void TC_034_TransferAmountWithDecimals()
        {
            // Amount là số thập phân hợp lệ
            transferPage.TransferMoney("10.5");
            Assert.IsTrue(transferPage.IsTransferSuccessful(), "Lỗi: Hệ thống không chấp nhận số thập phân hợp lệ!");
        }

        [Test, Category("Logic")]
        public void TC_035_TransferNegativeAmount()
        {
            // Amount âm (Hệ thống ngân hàng thực tế phải chặn)
            transferPage.TransferMoney("-10");
            Assert.IsFalse(transferPage.IsTransferSuccessful(), "Bug: Hệ thống cho phép chuyển số tiền âm!");
        }

        [Test, Category("Logic")]
        public void TC_036_TransferZeroAmount()
        {
            // Amount bằng 0
            transferPage.TransferMoney("0");
            Assert.IsFalse(transferPage.IsTransferSuccessful(), "Bug: Hệ thống cho phép thực hiện giao dịch 0 đồng!");
        }

        [Test, Category("Logic")]
        public void TC_037_TransferSameAccount()
        {
            // From account và To account trùng nhau
            transferPage.TransferMoneySameAccount("50");
            Assert.IsFalse(transferPage.IsTransferSuccessful(), "Bug: Hệ thống cho phép chuyển tiền vào chính tài khoản nguồn!");
        }

        [Test, Category("Limit")]
        public void TC_038_TransferExceedingBalance()
        {
            // Amount lớn hơn số dư
            transferPage.TransferMoney("9999999");
            Assert.IsTrue(transferPage.GetAmountErrorMessage().Contains("balance"), "Bug: Không chặn giao dịch vượt quá số dư tài khoản!");
        }

        [Test, Category("Performance")]
        public void TC_039_SpamTransferButton()
        {
            // Nhấn liên tiếp nút Transfer nhiều lần
            transferPage.TransferMoney("10");
            transferPage.SpamClickTransfer(3); // Cố tình nhấn đúp thêm 3 lần

            // Nút transfer phải bị vô hiệu hóa hoặc không được crash web
            Assert.IsTrue(transferPage.IsTransferSuccessful(), "Bug UX: Hệ thống bị lỗi hoặc tạo giao dịch trùng lặp khi spam nút Transfer.");
        }
    }
}