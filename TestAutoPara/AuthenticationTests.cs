using NUnit.Framework;
using OpenQA.Selenium;
using System;

namespace ParaBankAutomation
{
    [TestFixture]
    public class AuthenticationTests : BaseTest
    {
        private LoginPage loginPage;

        [SetUp]
        public void SetupLogin()
        {
            loginPage = new LoginPage(driver);

            // Đảm bảo mỗi lần test đều bắt đầu từ trang chủ
            driver.Navigate().GoToUrl(PARABANK_URL);
        }

        // === HÀM HỖ TRỢ ĐIỀN FORM ĐĂNG KÝ SIÊU TỐC ===
        private void FillRegisterForm(string fName, string lName, string street, string city, string state, string zip, string phone, string ssn, string user, string pass, string confirm)
        {
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/register.htm");
            driver.FindElement(By.Id("customer.firstName")).SendKeys(fName);
            driver.FindElement(By.Id("customer.lastName")).SendKeys(lName);
            driver.FindElement(By.Id("customer.address.street")).SendKeys(street);
            driver.FindElement(By.Id("customer.address.city")).SendKeys(city);
            driver.FindElement(By.Id("customer.address.state")).SendKeys(state);
            driver.FindElement(By.Id("customer.address.zipCode")).SendKeys(zip);
            driver.FindElement(By.Id("customer.phoneNumber")).SendKeys(phone);
            driver.FindElement(By.Id("customer.ssn")).SendKeys(ssn);
            driver.FindElement(By.Id("customer.username")).SendKeys(user);
            driver.FindElement(By.Id("customer.password")).SendKeys(pass);
            driver.FindElement(By.Id("repeatedPassword")).SendKeys(confirm);

            driver.FindElement(By.XPath("//input[@value='Register']")).Click();
            System.Threading.Thread.Sleep(1500); // Đợi 1.5s cho web xử lý
        }

        // =======================================================
        // 🔴 5 TEST CASE ĐĂNG KÝ (TS_REG)
        // =======================================================

        [Test, Category("Smoke")]
        public void TC_001_RegisterSuccessfully()
        {
            // Nick duy nhất để test đăng ký thành công
            string uniqueUser = "minhhoang114321_" + DateTime.Now.ToString("HHmmss");
            FillRegisterForm("Minh", "Hoang", "Su Van Hanh", "HCM", "HCM", "700000", "0123456789", "114321", uniqueUser, "password123", "password123");

            // Thằng ParaBank khi đăng ký thành công nó sẽ hiện câu này thay vì "Account created successfully"
            string successMsg = driver.FindElement(By.XPath("//div[@id='rightPanel']/p")).Text;
            Assert.IsTrue(successMsg.Contains("account was created successfully"), "Lỗi: Đăng ký hợp lệ nhưng không thành công.");
        }

        [Test, Category("Validation")]
        public void TC_002_RegisterEmptyFirstName()
        {
            // Bỏ trống First Name ("")
            FillRegisterForm("", "Hoang", "Su Van Hanh", "HCM", "HCM", "700000", "0123456789", "114321", "testuser_fn", "123", "123");
            string error = driver.FindElement(By.Id("customer.firstName.errors")).Text;
            Assert.AreEqual("First name is required.", error, "Lỗi: Không báo lỗi khi bỏ trống First Name.");
        }

        [Test, Category("Validation")]
        public void TC_010_RegisterEmptyUsername()
        {
            // Bỏ trống Username ("")
            FillRegisterForm("Minh", "Hoang", "Su Van Hanh", "HCM", "HCM", "700000", "0123456789", "114321", "", "123", "123");
            string error = driver.FindElement(By.Id("customer.username.errors")).Text;
            Assert.AreEqual("Username is required.", error, "Lỗi: Không báo lỗi khi bỏ trống Username.");
        }

        [Test, Category("Logic")]
        public void TC_013_RegisterDuplicateUsername()
        {
            // Cố tình dùng Username "john" đã tồn tại (Theo đúng file Excel)
            FillRegisterForm("John", "Doe", "Street", "City", "State", "12345", "123456", "111", "john", "123", "123");
            string error = driver.FindElement(By.Id("customer.username.errors")).Text;
            Assert.AreEqual("This username already exists.", error, "Bug Logic: Không chặn đăng ký trùng Username.");
        }

        [Test, Category("Logic")]
        public void TC_014_RegisterPasswordMismatch()
        {
            // Mật khẩu 1 đằng (123), Confirm 1 nẻo (456)
            FillRegisterForm("Minh", "Hoang", "Su Van Hanh", "HCM", "HCM", "700000", "0123456789", "114321", "user_mismatch", "123", "456");
            string error = driver.FindElement(By.Id("repeatedPassword.errors")).Text;
            Assert.AreEqual("Passwords did not match.", error, "Bug Logic: Không báo lỗi khi Password và Confirm khác nhau.");
        }

        // =======================================================
        // 🟢 5 TEST CASE ĐĂNG NHẬP (TS_LOG) & ĐĂNG XUẤT
        // =======================================================

        [Test, Category("Smoke")]
        public void TC_017_LoginSuccessfully()
        {
            // 1. Dùng hàm bất tử bên BaseTest tạo 1 nick có thật
            string validUser = AutoRegisterAndLogOut();

            // 2. Đăng nhập bằng nick vừa tạo
            loginPage.LoginAs(validUser, "password123");
            Assert.IsTrue(loginPage.IsLoginSuccessful(), "Lỗi: Đăng nhập hợp lệ thất bại.");
        }

        [Test, Category("Validation")]
        public void TC_018_LoginWrongUsername()
        {
            // Nhập sai Username ("wrong" như trong Excel)
            loginPage.LoginAs("wrong", "123");
            Assert.AreEqual("The username and password could not be verified.", loginPage.GetErrorMessage(), "Lỗi: Không báo lỗi khi sai Username.");
        }

        [Test, Category("Validation")]
        public void TC_019_LoginWrongPassword()
        {
            // Tạo nick thật nhưng cố tình nhập pass "999" (Theo đúng Excel)
            string validUser = AutoRegisterAndLogOut();
            loginPage.LoginAs(validUser, "999");
            Assert.AreEqual("The username and password could not be verified.", loginPage.GetErrorMessage(), "Lỗi: Không báo lỗi khi sai Password.");
        }

        [Test, Category("Validation")]
        public void TC_021_LoginEmptyUsername()
        {
            // Bỏ trống Username
            loginPage.LoginAs("", "123");
            Assert.AreEqual("Please enter a username and password.", loginPage.GetErrorMessage(), "Lỗi: Không báo lỗi khi trống Username.");
        }

        [Test, Category("Smoke")]
        public void TC_024_LogoutSuccessfully()
        {
            // Đăng nhập vào trong trước
            string validUser = AutoRegisterAndLogOut();
            loginPage.LoginAs(validUser, "password123");

            // Thực hiện click Đăng xuất
            loginPage.ClickLogout();

            // Nếu IsLoginSuccessful() trả về false nghĩa là mất nút Logout (đã văng ra ngoài)
            Assert.IsFalse(loginPage.IsLoginSuccessful(), "Lỗi: Đăng xuất thất bại, vẫn còn ở trong hệ thống.");
        }
    }
}