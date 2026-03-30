using CoreLayer.WebDriver.WebDriverWrapper;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BusinessLayer.PageObjects
{
    public abstract class BasePage
    {
        protected readonly IWebDriver _driver;
        protected readonly WebDriverWait _wait;

        protected BasePage()
        {
            _driver = Browser.Instance.Driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        // Uses explicit wait — safe for both Chrome and Firefox load speeds.
        protected IWebElement FindElement(string cssSelector) =>
            _wait.Until(d => d.FindElement(By.CssSelector(cssSelector)));

        protected IReadOnlyCollection<IWebElement> FindElements(string cssSelector) =>
            _driver.FindElements(By.CssSelector(cssSelector));

        protected void Click(string cssSelector) =>
            FindElement(cssSelector).Click();

        protected void TypeText(string cssSelector, string text)
        {
            var element = FindElement(cssSelector);
            element.Clear();
            element.SendKeys(text);
        }

        protected string GetText(string cssSelector) =>
            FindElement(cssSelector).Text;

        // Uses direct FindElement without wait — intentionally returns false if not present.
        protected bool IsElementVisible(string cssSelector)
        {
            try
            {
                return _driver.FindElement(By.CssSelector(cssSelector)).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        protected void SelectByValue(string cssSelector, string value)
        {
            var element = FindElement(cssSelector);
            new SelectElement(element).SelectByValue(value);
        }
    }
}