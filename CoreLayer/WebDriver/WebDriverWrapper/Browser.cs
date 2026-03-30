using OpenQA.Selenium;

namespace CoreLayer.WebDriver.WebDriverWrapper
{
    // Singleton pattern — one Browser instance per thread via ThreadLocal.
    // This ensures parallel xUnit tests each get their own isolated driver instance.
    public sealed class Browser
    {
        private static readonly ThreadLocal<Browser?> ThreadInstance = new();

        private Browser(IWebDriver driver)
        {
            Driver = driver;
        }

        public static Browser Instance =>
            ThreadInstance.Value ?? throw new InvalidOperationException(
                "Browser has not been initialized. Call Browser.Initialize() first.");

        public static void Initialize(IWebDriver driver)
        {
            ThreadInstance.Value = new Browser(driver);
        }

        public static void Terminate()
        {
            ThreadInstance.Value?.Driver.Quit();
            ThreadInstance.Value = null;
        }

        public IWebDriver Driver { get; }

        public void NavigateTo(string url)  => Driver.Navigate().GoToUrl(url);

        public void Maximize()              => Driver.Manage().Window.Maximize();

        public string CurrentUrl            => Driver.Url;
    }
}