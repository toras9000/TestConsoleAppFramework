using ConsoleAppFramework;
using Microsoft.Extensions.Options;
using TestConsoleAppFramework.Config;
using TestConsoleAppFramework.Services;

namespace TestConsoleAppFramework;

[RegisterCommands]
public class Commands
{
    /// <summary>サンプル</summary>
    /// <param name="name">-n, 名前</param>
    /// <param name="flag">-f, フラグ</param>
    [Command("sample")]
    public void Sample(
        [FromServices] ITestService service,
        [FromServices] IOptions<AppConfig> config,
        string name,
        bool flag = false
    )
    {
        Console.WriteLine($"Name: {service.Decorate(name)}");
        Console.WriteLine($"Flag: {flag}");
        Console.WriteLine($"Info: {config.Value.Info}");
    }
}
