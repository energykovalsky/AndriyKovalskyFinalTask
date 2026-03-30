namespace TestLayer.Base
{
    public abstract class BaseTest : IDisposable
    {
        protected static void InitBrowser(BrowserType browserType)
        {
            TestLogger.Logger.Information(
                "Initializing {BrowserType} browser", browserType);

            var driver = DriverFactory.Create(browserType);
            Browser.Initialize(driver);
            Browser.Instance.Maximize();

            TestLogger.Logger.Information(
                "{BrowserType} browser initialized successfully", browserType);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                TestLogger.Logger.Information("Disposing browser and closing session");
                Browser.Terminate();
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}