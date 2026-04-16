using System;

namespace MyTestingFramework.Framework;

// Помечаем классы, в которых есть тесты
[AttributeUsage(AttributeTargets.Class)]
public class MyTestClassAttribute : Attribute { }

// Основной атрибут для тестовых методов
[AttributeUsage(AttributeTargets.Method)]
public class MyTestAttribute : Attribute
{
    // Описание теста
    public string Description { get; set; } = string.Empty;
    
    // Приоритет (например, 1 - высокий, 10 - низкий)
    public int Priority { get; set; } = 0;
    
    // Флаг пропуска теста
    public bool Skip { get; set; } = false;

    public MyTestAttribute() { }
    
    public MyTestAttribute(string description)
    {
        Description = description;
    }
}

// Методы для подготовки и очистки контекста
[AttributeUsage(AttributeTargets.Method)]
public class MyBeforeAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Method)]
public class MyAfterAttribute : Attribute { }

// Атрибут для передачи параметров в тестовый метод (TestCase)
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class MyTestCaseAttribute : Attribute
{
    public object[] Args { get; }

    public MyTestCaseAttribute(params object[] args)
    {
        Args = args;
    }
}