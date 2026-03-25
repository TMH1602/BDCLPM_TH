using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace ParaBankAutomation
{
    public class BillPayPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public BillPayPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // =====================================
        // ?? T?A ?? ??Y ?? 9 Ô NH?P LI?U
        // =====================================
        private By txtName = By.Name("payee.name");
        private By txtAddress = By.Name("payee.address.street");
        private By txtCity = By.Name("payee.address.city");
        private By txtState = By.Name("payee.address.state");
        private By txtZip = By.Name("payee.address.zipCode");
        private By txtPhone = By.Name("payee.phoneNumber");
        private By txtAccount = By.Name("payee.accountNumber");
        private By txtVerifyAccount = By.Name("verifyAccount");
        private By txtAmount = By.Name("amount");

        private By btnSendPayment = By.XPath("//input[@value='Send Payment']");
        private By lblSuccessMessage = By.XPath("//h1[text()='Bill Payment Complete']");

        // Hàm m?i: ?i?n t?c ?? bàn th? full 9 tr??ng
        public void FillFullPaymentDetails(string name, string address, string city, string state, string zip, string phone, string account, string verifyAccount, string amount)
        {
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(txtName));

            driver.FindElement(txtName).Clear();
            driver.FindElement(txtName).SendKeys(name);

            driver.FindElement(txtAddress).Clear();
            driver.FindElement(txtAddress).SendKeys(address);

            driver.FindElement(txtCity).Clear();
            driver.FindElement(txtCity).SendKeys(city);

            driver.FindElement(txtState).Clear();
            driver.FindElement(txtState).SendKeys(state);

            driver.FindElement(txtZip).Clear();
            driver.FindElement(txtZip).SendKeys(zip);

            driver.FindElement(txtPhone).Clear();
            driver.FindElement(txtPhone).SendKeys(phone);

            driver.FindElement(txtAccount).Clear();
            driver.FindElement(txtAccount).SendKeys(account);

            driver.FindElement(txtVerifyAccount).Clear();
            driver.FindElement(txtVerifyAccount).SendKeys(verifyAccount);

            driver.FindElement(txtAmount).Clear();
            driver.FindElement(txtAmount).SendKeys(amount);
        }

        public void ClickSendPayment()
        {
            driver.FindElement(btnSendPayment).Click();
            System.Threading.Thread.Sleep(2000); // ??i web x? lý giao d?ch
        }

        public bool IsPaymentSuccessful()
        {
            try { return driver.FindElement(lblSuccessMessage).Displayed; }
            catch (NoSuchElementException) { return false; }
        }
    }
}