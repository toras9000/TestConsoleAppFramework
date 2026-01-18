namespace TestConsoleAppFramework.Services;

public interface ITestService
{
    string Decorate(string text);
}

public class TestService : ITestService
{
    public string Decorate(string text)
    {
        return $"<<{text}>>";
    }
}
