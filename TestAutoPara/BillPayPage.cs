using OpenQA.Selenium;

namespace ParaBankAutomation
{
	public class BillPayPage
	{
		private IWebDriver driver;
		public BillPayPage(IWebDriver driver) { this.driver = driver; }

		private By txtPayeeName = By.Name("payee.name");
		private By txtAccount = By.Name("payee.accountNumber");
		private By txtVerifyAccount = By.Name("verifyAccount");
		private By txtAmount = By.Name("amount");
		private By btnSendPayment = By.XPath("//input[@value='Send Payment']");
		private By lblSuccessMessage = By.XPath("//h1[text()='Bill Payment Complete']");

		public void FillPaymentDetails(string name, string account, string verifyAcc, string amount)
		{
			driver.FindElement(txtPayeeName).SendKeys(name);
			driver.FindElement(txtAccount).SendKeys(account);
			driver.FindElement(txtVerifyAccount).SendKeys(verifyAcc);
			driver.FindElement(txtAmount).SendKeys(amount);
		}

		public void ClickSendPayment() { driver.FindElement(btnSendPayment).Click(); }

		public bool IsPaymentSuccessful()
		{
			try
			{
				System.Threading.Thread.Sleep(1000); // ??i load k?t qu?
				return driver.FindElement(lblSuccessMessage).Displayed;
			}
			catch (NoSuchElementException) { return false; }
		}
	}
}