using NUnit.Framework;
using OpenQA.Selenium;

namespace ParaBankAutomation
{
    [TestFixture]
    public class AuthenticationTests : BaseTest
    {
        private LoginPage loginPage;

        [SetUp]
        public void SetupLogin() { loginPage = new LoginPage(driver); }

        [Test, Category("Smoke")]
        public void TC_017_LoginSuccess()
        {
            loginPage.LoginAs("hoang114321", "123456");
            Assert.IsTrue(loginPage.IsLoginSuccessful(), "Đăng nhập hợp lệ thất bại.");
        }

        [Test, Category("Validation")]
        public void TC_018_LoginWrongUsername()
        {
            loginPage.LoginAs("hoang_sai", "123456");
            Assert.AreEqual("The username and password could not be verified.", loginPage.GetErrorMessage());
        }

        [Test, Category("Validation")]
        public void TC_019_LoginWrongPassword()
        {
            loginPage.LoginAs("hoang114321", "sai_pass");
            Assert.AreEqual("The username and password could not be verified.", loginPage.GetErrorMessage());
        }

        [Test, Category("Validation")]
        public void TC_020_LoginNonExistentUser()
        {
            loginPage.LoginAs("ghost_user_9999", "123456");
            Assert.AreEqual("The username and password could not be verified.", loginPage.GetErrorMessage());
        }

        [Test, Category("Validation")]
        public void TC_021_LoginEmptyUsername()
        {
            loginPage.LoginAs("", "123456");
            Assert.AreEqual("Please enter a username and password.", loginPage.GetErrorMessage());
        }

        [Test, Category("Validation")]
        public void TC_022_LoginEmptyPassword()
        {
            loginPage.LoginAs("hoang114321", "");
            Assert.AreEqual("Please enter a username and password.", loginPage.GetErrorMessage());
        }

        [Test, Category("Validation")]
        public void TC_023_LoginEmptyBothFields()
        {
            loginPage.LoginAs("", "");
            Assert.AreEqual("Please enter a username and password.", loginPage.GetErrorMessage());
        }

        [Test, Category("Smoke")]
        public void TC_024_LogoutSuccessful()
        {
            loginPage.LoginAs("hoang114321", "123456");
            loginPage.ClickLogout();
            Assert.IsFalse(loginPage.IsLoginSuccessful(), "Đăng xuất thất bại.");
        }

        [Test, Category("UI")]
        public void TC_025_PasswordIsMasked()
        {
            string type = driver.FindElement(By.Name("password")).GetAttribute("type");
            Assert.AreEqual("password", type, "Mật khẩu không được che (ẩn).");
        }

        [Test, Category("UX")]
        public void TC_028_LoginWithEnterKey()
        {
            loginPage.EnterUsername("hoang114321");
            loginPage.EnterPasswordAndPressEnter("123456");
            Assert.IsTrue(loginPage.IsLoginSuccessful(), "Lỗi UX: Không thể nhấn Enter để đăng nhập!");
        }
    }
}