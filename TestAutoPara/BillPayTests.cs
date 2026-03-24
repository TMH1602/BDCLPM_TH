using NUnit.Framework;
using OpenQA.Selenium;

namespace ParaBankAutomation
{
    [TestFixture]
    public class BillPayTests : BaseTest
    {
        private LoginPage loginPage;
        private BillPayPage billPayPage;

        [SetUp]
        public void SetupBillPay()
        {
            loginPage = new LoginPage(driver);
            loginPage.LoginAs("hoang114321", "123456");
            driver.FindElement(By.LinkText("Bill Pay")).Click();
            billPayPage = new BillPayPage(driver);
        }

        [Test, Category("Smoke")]
        public void TC_050_PayBillSuccessfully()
        {
            billPayPage.FillPaymentDetails("Tien Dien", "12345", "12345", "50");
            billPayPage.ClickSendPayment();
            Assert.IsTrue(billPayPage.IsPaymentSuccessful(), "Lỗi: Giao dịch thanh toán hợp lệ bị từ chối.");
        }

        [Test, Category("Validation")]
        public void TC_051_PayBillEmptyPayeeName()
        {
            billPayPage.FillPaymentDetails("", "12345", "12345", "50");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Lỗi Validation: Cho phép thanh toán khi thiếu Payee Name.");
        }

        [Test, Category("Validation")]
        public void TC_052_PayBillMismatchedAccount()
        {
            billPayPage.FillPaymentDetails("Tien Nuoc", "12345", "99999", "50");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Lỗi Logic: Không kiểm tra đối chiếu số tài khoản nhập lại.");
        }

        [Test, Category("Validation")]
        public void TC_053_PayBillEmptyAmount()
        {
            billPayPage.FillPaymentDetails("Internet", "12345", "12345", "");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Lỗi Validation: Cho phép thanh toán hóa đơn rỗng.");
        }

        [Test, Category("Logic")]
        public void TC_054_PayBillNegativeAmount()
        {
            billPayPage.FillPaymentDetails("Tien Dien", "12345", "12345", "-100");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Bug Logic nghiêm trọng: Chấp nhận thanh toán số tiền âm.");
        }

        [Test, Category("Logic")]
        public void TC_055_PayBillZeroAmount()
        {
            billPayPage.FillPaymentDetails("Tien Dien", "12345", "12345", "0");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Bug Logic: Hệ thống xử lý giao dịch 0 đồng.");
        }

        [Test, Category("Validation")]
        public void TC_056_PayBillAlphabeticAmount()
        {
            billPayPage.FillPaymentDetails("Tien Dien", "12345", "12345", "abc");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Lỗi Validation: Trường số tiền không chặn ký tự chữ cái.");
        }

        [Test, Category("Validation")]
        public void TC_057_PayBillSpecialCharsInAccount()
        {
            billPayPage.FillPaymentDetails("Tien Dien", "@#$%", "@#$%", "50");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Lỗi Validation: Account Number cho phép ký tự đặc biệt.");
        }

        [Test, Category("UI")]
        public void TC_058_VerifyAccountFieldType()
        {
            string accType = driver.FindElement(By.Name("payee.accountNumber")).GetAttribute("type");
            Assert.AreEqual("text", accType, "Lỗi UI: Trường số tài khoản không hiển thị dạng văn bản thuần.");
        }

        [Test, Category("Security")]
        public void TC_059_AccessBillPayWithoutLogin()
        {
            loginPage.ClickLogout();
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/billpay.htm");
            Assert.IsTrue(driver.Url.Contains("index.htm"), "Lỗi Bảo mật: Không chặn truy cập trái phép vào Bill Pay.");
        }
    }
}