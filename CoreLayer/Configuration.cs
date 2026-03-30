using Microsoft.Extensions.Configuration;

namespace CoreLayer
{
    public static class Configuration
    {
        private static readonly IConfigurationRoot Config;

        static Configuration()
        {
            Config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();
        }

        public static string BaseUrl => Config["BaseUrl"]!;
        public static BrowserType Browser => Enum.Parse<BrowserType>(Config["Browser"]!);
    }
}