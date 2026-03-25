using OpenQA.Selenium;
using System;

namespace ParaBankAutomation
{
    public class FindTransactionsPage
    {
        private IWebDriver driver;

        public FindTransactionsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // =====================================
        // 🎯 TỌA ĐỘ "XE TĂNG" - KHÔNG THỂ TRẬT
        // =====================================
        // Tìm ô nhập liệu bằng cách chứa từ khóa hoặc theo loại (type='text')
        private By txtTransactionId = By.XPath("//input[contains(@ng-model, 'transactionId') or contains(@id, 'transactionId')]");
        private By txtDate = By.XPath("//input[contains(@ng-model, 'onDate') or contains(@id, 'onDate')]");
        private By txtAmount = By.XPath("//input[contains(@ng-model, 'amount') or contains(@id, 'amount')]");

        // Tìm nút bấm bằng thứ tự (Index) từ trên xuống dưới trang web
        private By btnFindById = By.XPath("(//button[@class='button' and @type='submit'])[1]");
        private By btnFindByDate = By.XPath("(//button[@class='button' and @type='submit'])[2]");
        private By btnFindByAmount = By.XPath("(//button[@class='button' and @type='submit'])[4]"); // Lưu ý: Khoảng ngày chiếm nút số 3, nên Amount là số 4

        private By lblResultTitle = By.XPath("//h1[contains(text(), 'Transaction Results')]");
        private By lblErrorMessage = By.XPath("//p[@class='error' or contains(@ng-if, 'error')]");

        // =====================================
        // 🚀 CÁC HÀM XỬ LÝ (Nghỉ 3 giây trước khi gõ)
        // =====================================

        public void FindById(string id)
        {
            System.Threading.Thread.Sleep(3000); // Ép chờ hẳn 3 giây cho Form hiện ra
            driver.FindElement(txtTransactionId).Clear();
            driver.FindElement(txtTransactionId).SendKeys(id);
            driver.FindElement(btnFindById).Click();
        }

        public void SpamFindById(string id, int times)
        {
            System.Threading.Thread.Sleep(3000);
            driver.FindElement(txtTransactionId).SendKeys(id);
            for (int i = 0; i < times; i++) { driver.FindElement(btnFindById).Click(); }
        }

        public void FindByDate(string date)
        {
            System.Threading.Thread.Sleep(3000);
            driver.FindElement(txtDate).Clear();
            driver.FindElement(txtDate).SendKeys(date);
            driver.FindElement(btnFindByDate).Click();
        }

        public void FindByAmount(string amount)
        {
            System.Threading.Thread.Sleep(3000);
            driver.FindElement(txtAmount).Clear();
            driver.FindElement(txtAmount).SendKeys(amount);
            driver.FindElement(btnFindByAmount).Click();
        }

        public bool IsResultDisplayed()
        {
            try
            {
                System.Threading.Thread.Sleep(2000);
                return driver.FindElement(lblResultTitle).Displayed;
            }
            catch (NoSuchElementException) { return false; }
        }

        public string GetErrorMessage()
        {
            try
            {
                System.Threading.Thread.Sleep(2000);
                return driver.FindElement(lblErrorMessage).Text;
            }
            catch (NoSuchElementException) { return ""; }
        }
    }
}