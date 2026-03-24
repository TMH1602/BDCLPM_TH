using OpenQA.Selenium;

namespace ParaBankAutomation
{
    public class LoginPage
    {
        private IWebDriver driver;

        public LoginPage(IWebDriver driver) { this.driver = driver; }

        private By txtUsername = By.Name("username");
        private By txtPassword = By.Name("password");
        private By btnLogin = By.XPath("//input[@value='Log In']");
        private By lblErrorMessage = By.XPath("//p[@class='error']");
        private By linkLogout = By.LinkText("Log Out");

        public void EnterUsername(string username)
        {
            driver.FindElement(txtUsername).Clear();
            driver.FindElement(txtUsername).SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            driver.FindElement(txtPassword).Clear();
            driver.FindElement(txtPassword).SendKeys(password);
        }

        public void EnterPasswordAndPressEnter(string password)
        {
            driver.FindElement(txtPassword).SendKeys(password + Keys.Enter);
        }

        public void ClickLogin() { driver.FindElement(btnLogin).Click(); }

        public void LoginAs(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
        }

        public string GetErrorMessage() { return driver.FindElement(lblErrorMessage).Text; }

        public bool IsLoginSuccessful()
        {
            try { return driver.FindElement(linkLogout).Displayed; }
            catch (NoSuchElementException) { return false; }
        }

        public void ClickLogout() { driver.FindElement(linkLogout).Click(); }
    }
}