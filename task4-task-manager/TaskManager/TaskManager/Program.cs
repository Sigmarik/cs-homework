using TaskManager.UI;

namespace TaskManager;

class Program
{
    static async Task Main(string[] args)
    {
        await ConsoleInterface.StartAsync();
    }
}