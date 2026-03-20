using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NLog;
using NLog.Extensions.Logging;

using MsLogLevel = Microsoft.Extensions.Logging.LogLevel;

namespace GenetecEventListener;

static class Program
{
    static async Task Main(string[] args)
    {
        var logger = LogManager.Setup()
            .LoadConfigurationFromFile("nlog.config")
            .GetCurrentClassLogger();

        logger.Info("Application starting");

        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var genetecConfig = configuration
            .GetSection("GenetecConfiguration")
            .Get<GenetecConfiguration>();

        var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.ClearProviders();
            builder.SetMinimumLevel(MsLogLevel.Error);
            builder.AddNLog();
        });

        var workerLogger = loggerFactory.CreateLogger<Worker>();

        var options = Options.Create(genetecConfig);

        var worker = new Worker(workerLogger, options);

        await worker.RunAsync();

        logger.Info("Application finished");
    }
}