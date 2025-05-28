
using Microsoft.AspNetCore.Hosting;
using System.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

namespace acuerdos_api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // var logger = new LoggerConfiguration()
            //  .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Error)
            //  .CreateLogger();

            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();

                })
                 .ConfigureLogging(logging =>
                 {
                     logging.ClearProviders();
                     logging.SetMinimumLevel(LogLevel.Debug);
                 })
                .UseSerilog((HostBuilderContext context, LoggerConfiguration logger) =>
                {
                    logger.ReadFrom.Configuration(context.Configuration.GetSection("Logging"));
                }
                );        
    }
}
