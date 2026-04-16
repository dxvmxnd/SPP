using System;
using System.Reflection;
using System.Threading.Tasks;
using MyTestingFramework.Runner;

namespace MyTestingFramework;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Title = "Custom Unit Test Framework";

        // Получаем текущую сборку, в которой лежат наши тесты
        Assembly currentAssembly = Assembly.GetExecutingAssembly();

        TestExecutor executor = new TestExecutor();
        
        // Запускаем процесс тестирования
        await executor.RunTestsAsync(currentAssembly);

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}