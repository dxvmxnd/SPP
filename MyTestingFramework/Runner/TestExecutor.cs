using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using MyTestingFramework.Framework;

namespace MyTestingFramework.Runner;

public class TestExecutor
{
    // Вспомогательный класс для хранения статистики
    private class TestResult
    {
        public int Passed { get; set; }
        public int Failed { get; set; }
    }

    public async Task RunTestsAsync(Assembly assembly)
    {
        var testClasses = assembly.GetTypes()
            .Where(t => t.GetCustomAttribute<MyTestClassAttribute>() != null);

        int totalPassed = 0;
        int totalFailed = 0;
        int totalSkipped = 0;

        Console.WriteLine($"=== Запуск тестов в сборке: {assembly.GetName().Name} ===\n");

        foreach (var type in testClasses)
        {
            Console.WriteLine($"Класс: {type.Name}");

            var beforeMethod = type.GetMethods().FirstOrDefault(m => m.GetCustomAttribute<MyBeforeAttribute>() != null);
            var afterMethod = type.GetMethods().FirstOrDefault(m => m.GetCustomAttribute<MyAfterAttribute>() != null);

            var testMethods = type.GetMethods()
                .Where(m => m.GetCustomAttribute<MyTestAttribute>() != null)
                .OrderBy(m => m.GetCustomAttribute<MyTestAttribute>()!.Priority);

            foreach (var method in testMethods)
            {
                var attr = method.GetCustomAttribute<MyTestAttribute>()!;
                
                if (attr.Skip)
                {
                    Console.WriteLine($"  [SKIP] {method.Name} (Причина: пропущен)");
                    totalSkipped++;
                    continue;
                }

                var testCases = method.GetCustomAttributes<MyTestCaseAttribute>().ToList();
                
                if (!testCases.Any())
                {
                    var result = await ExecuteTestMethod(type, method, null, beforeMethod, afterMethod, attr.Description);
                    totalPassed += result.Passed;
                    totalFailed += result.Failed;
                }
                else
                {
                    foreach (var testCase in testCases)
                    {
                        var result = await ExecuteTestMethod(type, method, testCase.Args, beforeMethod, afterMethod, attr.Description);
                        totalPassed += result.Passed;
                        totalFailed += result.Failed;
                    }
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine("=====================================");
        Console.WriteLine($"Итог: Пройдено: {totalPassed}, Провалено: {totalFailed}, Пропущено: {totalSkipped}");
        Console.WriteLine("=====================================");
    }

    private async Task<TestResult> ExecuteTestMethod(Type type, MethodInfo method, object[]? args, MethodInfo? before, MethodInfo? after, string desc)
    {
        var result = new TestResult();
        object? instance = Activator.CreateInstance(type);
        string argsInfo = args != null && args.Length > 0 ? $"({string.Join(", ", args)})" : "";
        string testName = string.IsNullOrEmpty(desc) ? method.Name : desc;

        try
        {
            // Setup
            before?.Invoke(instance, null);

            // Вызов метода через рефлексию
            object? taskResult = method.Invoke(instance, args);
            
            // Если метод асинхронный, дожидаемся его
            if (taskResult is Task task)
            {
                await task;
            }

            // Teardown
            after?.Invoke(instance, null);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  [PASS] {testName} {argsInfo}");
            result.Passed = 1;
        }
        catch (TargetInvocationException ex) 
        {
            // Извлекаем реальную причину ошибки из InnerException
            var actualException = ex.InnerException ?? ex;
            
            if (actualException is MyAssertException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [FAIL] {testName} {argsInfo} -> {actualException.Message}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"  [ERROR] {testName} {argsInfo} -> Ошибка: {actualException.Message}");
            }
            result.Failed = 1;
        }
        finally
        {
            Console.ResetColor();
        }

        return result;
    }
}