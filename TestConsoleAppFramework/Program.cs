using ConsoleAppFramework;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TestConsoleAppFramework.Config;
using TestConsoleAppFramework.Services;

var app = ConsoleApp.Create();
app.ConfigureEmptyConfiguration(builder =>
{
    builder.SetBasePath(AppContext.BaseDirectory);
    builder.AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appconfig.json"), optional: true);
});
app.ConfigureServices((context, configuration, services) =>
{
    services.Configure<AppConfig>(c => CondigureAppConfig(configuration, c));
    services.AddTransient<ITestService, TestService>();
});
static void CondigureAppConfig(IConfiguration configuration, AppConfig config)
{
    configuration.Bind(config);
}

app.Run(args);
