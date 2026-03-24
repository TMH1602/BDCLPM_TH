using OpenQA.Selenium;

namespace ParaBankAutomation
{
    public class FindTransactionsPage
    {
        private IWebDriver driver;
        public FindTransactionsPage(IWebDriver driver) { this.driver = driver; }

        private By txtTransactionId = By.Id("criteria.transactionId");
        private By btnFindById = By.XPath("//button[@ng-click=\"criteria.searchType = 'ID'\"]");
        private By txtDate = By.Id("criteria.onDate");
        private By btnFindByDate = By.XPath("//button[@ng-click=\"criteria.searchType = 'DATE'\"]");
        private By txtAmount = By.Id("criteria.amount");
        private By btnFindByAmount = By.XPath("//button[@ng-click=\"criteria.searchType = 'AMOUNT'\"]");
        private By lblResultTitle = By.XPath("//h1[text()='Transaction Results']");
        private By lblErrorMessage = By.XPath("//p[@class='error']");

        public void FindById(string id)
        {
            driver.FindElement(txtTransactionId).Clear();
            driver.FindElement(txtTransactionId).SendKeys(id);
            driver.FindElement(btnFindById).Click();
        }

        public void SpamFindById(string id, int times)
        {
            driver.FindElement(txtTransactionId).SendKeys(id);
            for (int i = 0; i < times; i++) { driver.FindElement(btnFindById).Click(); }
        }

        public void FindByDate(string date)
        {
            driver.FindElement(txtDate).Clear();
            driver.FindElement(txtDate).SendKeys(date);
            driver.FindElement(btnFindByDate).Click();
        }

        public void FindByAmount(string amount)
        {
            driver.FindElement(txtAmount).Clear();
            driver.FindElement(txtAmount).SendKeys(amount);
            driver.FindElement(btnFindByAmount).Click();
        }

        public bool IsResultDisplayed()
        {
            try { System.Threading.Thread.Sleep(1000); return driver.FindElement(lblResultTitle).Displayed; }
            catch (NoSuchElementException) { return false; }
        }

        public string GetErrorMessage()
        {
            try { return driver.FindElement(lblErrorMessage).Text; }
            catch (NoSuchElementException) { return ""; }
        }
    }
}