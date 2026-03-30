using Serilog;

namespace TestLayer.Logging
{
    public static class TestLogger
    {
        private static readonly Lazy<Serilog.Core.Logger> LoggerInstance = new(CreateLogger);

        public static ILogger Logger => LoggerInstance.Value;

        private static Serilog.Core.Logger CreateLogger() =>
            new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(
                    outputTemplate:
                    "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .WriteTo.File(
                    path: "logs/test-run-.log",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate:
                    "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
    }
}