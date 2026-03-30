using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

namespace CoreLayer.WebDriver
{
    // Factory Method pattern — centralizes driver creation logic.
    // Adding a new browser requires only a new private method and a new enum value.
    public static class DriverFactory
    {
        public static IWebDriver Create(BrowserType browserType) =>
            browserType switch
            {
                BrowserType.Chrome => CreateChromeDriver(),
                BrowserType.Firefox => CreateFirefoxDriver(),
                _ => throw new ArgumentOutOfRangeException(nameof(browserType),
                    $"Unsupported browser type: {browserType}")
            };

        private static ChromeDriver CreateChromeDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-extensions");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            return new ChromeDriver(options);
        }

        private static FirefoxDriver CreateFirefoxDriver()
        {
            var options = new FirefoxOptions();
            return new FirefoxDriver(options);
        }
    }
}