using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace ParaBankAutomation
{
    public class TransferFundsPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public TransferFundsPage(IWebDriver driver)
        {
            this.driver = driver;
            // Chờ 10s để trang load xong danh sách tài khoản
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private By txtAmount = By.Id("amount");
        private By drpFromAccount = By.Id("fromAccountId");
        private By drpToAccount = By.Id("toAccountId");
        private By btnTransfer = By.XPath("//input[@value='Transfer']");
        private By lblSuccessTitle = By.XPath("//h1[text()='Transfer Complete!']");
        private By lblAmountError = By.Id("amount.errors");

        public void TransferMoney(string amount)
        {
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(txtAmount));
            var amountField = driver.FindElement(txtAmount);
            amountField.Clear();
            amountField.SendKeys(amount);
            driver.FindElement(btnTransfer).Click();
        }

        // Thêm hàm để chọn tài khoản trùng nhau (Cho TC_037)
        public void TransferMoneySameAccount(string amount)
        {
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(txtAmount));
            driver.FindElement(txtAmount).SendKeys(amount);

            // Lấy giá trị của tài khoản From
            var fromSelect = new SelectElement(driver.FindElement(drpFromAccount));
            string fromValue = fromSelect.SelectedOption.GetAttribute("value");

            // Chọn tài khoản To y chang tài khoản From
            var toSelect = new SelectElement(driver.FindElement(drpToAccount));
            toSelect.SelectByValue(fromValue);

            driver.FindElement(btnTransfer).Click();
        }

        // Dành cho TC_039 spam click
        public void SpamClickTransfer(int clicks)
        {
            for (int i = 0; i < clicks; i++)
            {
                driver.FindElement(btnTransfer).Click();
            }
        }

        public bool IsTransferSuccessful()
        {
            try { return driver.FindElement(lblSuccessTitle).Displayed; }
            catch (WebDriverTimeoutException) { return false; }
            catch (NoSuchElementException) { return false; }
        }

        public string GetAmountErrorMessage()
        {
            try { return driver.FindElement(lblAmountError).Text; }
            catch (NoSuchElementException) { return ""; }
        }
    }
}