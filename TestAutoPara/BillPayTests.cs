using NUnit.Framework;
using OpenQA.Selenium;

namespace ParaBankAutomation
{
    [TestFixture]
    public class BillPayTests : BaseTest
    {
        private BillPayPage billPayPage;

        [SetUp]
        public void SetupBillPay()
        {
            AutoRegisterAndLogin();
            driver.FindElement(By.LinkText("Bill Pay")).Click();
            System.Threading.Thread.Sleep(1000);
            billPayPage = new BillPayPage(driver);
        }

        [Test, Category("Smoke")]
        public void TC_061_PayBillSuccessfully()
        {
            
            billPayPage.FillFullPaymentDetails("Tien Dien", "123 Su Van Hanh", "HCM", "HCM", "700000", "0909123456", "12345", "12345", "50");
            billPayPage.ClickSendPayment();
            Assert.IsTrue(billPayPage.IsPaymentSuccessful(), "Lỗi: Giao dịch thanh toán hợp lệ bị từ chối.");
        }

        [Test, Category("Positive")]
        public void TC_062_PayBillDecimalAmount()
        {
            billPayPage.FillFullPaymentDetails("Tien Dien", "123 Su Van Hanh", "HCM", "HCM", "700000", "0909123456", "12345", "12345", "50.75");
            billPayPage.ClickSendPayment();
            Assert.IsTrue(billPayPage.IsPaymentSuccessful(), "Lỗi: Không thể thanh toán số tiền thập phân.");
        }

        [Test, Category("Positive")]
        public void TC_065_PayBillLargeAmount()
        {
            billPayPage.FillFullPaymentDetails("Tien Dien", "123 Su Van Hanh", "HCM", "HCM", "700000", "0909123456", "12345", "12345", "9999");
            billPayPage.ClickSendPayment();
            Assert.IsTrue(billPayPage.IsPaymentSuccessful(), "Lỗi: Không thể thanh toán số tiền lớn hợp lệ.");
        }

        [Test, Category("Validation")]
        public void TC_066_PayBillEmptyPayeeName()
        {
            // Bỏ trống tên (tham số đầu tiên)
            billPayPage.FillFullPaymentDetails("", "123 Su Van Hanh", "HCM", "HCM", "700000", "0909123456", "12345", "12345", "50");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Bug Validation: Cho phép thanh toán khi bỏ trống Payee Name.");
        }

        [Test, Category("Validation")]
        public void TC_072_PayBillEmptyAccount()
        {
            // Bỏ trống Account (tham số thứ 7)
            billPayPage.FillFullPaymentDetails("Tien Nuoc", "123 Su Van Hanh", "HCM", "HCM", "700000", "0909123456", "", "12345", "50");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Bug Validation: Cho phép thanh toán khi bỏ trống Account Number.");
        }

        [Test, Category("Logic")]
        public void TC_074_PayBillMismatchedAccount()
        {
            // Nhập lệnh tài khoản (111 và 222)
            billPayPage.FillFullPaymentDetails("Tien Nuoc", "123 Su Van Hanh", "HCM", "HCM", "700000", "0909123456", "111", "222", "50");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Bug Logic: Hệ thống không kiểm tra đối chiếu tài khoản (mismatch).");
        }

        [Test, Category("Validation")]
        public void TC_076_PayBillEmptyAmount()
        {
            // Bỏ trống Amount (tham số cuối)
            billPayPage.FillFullPaymentDetails("Internet", "123 Su Van Hanh", "HCM", "HCM", "700000", "0909123456", "12345", "12345", "");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Bug Validation: Cho phép thanh toán khi bỏ trống số tiền.");
        }

        [Test, Category("Validation")]
        public void TC_077_PayBillAlphabeticAmount()
        {
            // Gõ chữ abc vào ô Amount
            billPayPage.FillFullPaymentDetails("Internet", "123 Su Van Hanh", "HCM", "HCM", "700000", "0909123456", "12345", "12345", "abc");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Bug Validation: Trường số tiền không chặn ký tự chữ cái.");
        }

        [Test, Category("Validation")]


        public void TC_078_PayBillNegativeAmount()
        {
            // Số tiền âm
            billPayPage.FillFullPaymentDetails("Internet", "123 Su Van Hanh", "HCM", "HCM", "700000", "0909123456", "12345", "12345", "-50");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Bug Logic: Chấp nhận thanh toán số tiền âm.");
        }

        [Test, Category("Overdraft")]
        public void TC_083_PayBillExceedingBalance()
        {
            // Vượt hạn mức
            billPayPage.FillFullPaymentDetails("Tien Dien", "123 Su Van Hanh", "HCM", "HCM", "700000", "0909123456", "12345", "12345", "5000");
            billPayPage.ClickSendPayment();
            Assert.IsFalse(billPayPage.IsPaymentSuccessful(), "Bug Logic: Hệ thống không bắt lỗi thanh toán vượt quá số dư.");
        }
    }
}