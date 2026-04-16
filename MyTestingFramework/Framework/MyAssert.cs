using System;
using System.Collections;
using System.Linq;

namespace MyTestingFramework.Framework;

public static class MyAssert
{
    
    public static void IsNotEmpty(IEnumerable collection)
    {
        if (!collection.Cast<object>().Any())
            throw new MyAssertException("Collection is empty, but expected not empty.");
    }
    
    // 1. Равенство объектов
    public static void AreEqual(object? expected, object? actual)
    {
        if (!Equals(expected, actual))
            throw new MyAssertException($"Expected: {expected ?? "null"}, but got: {actual ?? "null"}");
    }

    // 2. Истинность
    public static void IsTrue(bool condition)
    {
        if (!condition) throw new MyAssertException("Condition is False, but expected True.");
    }

    // 3. Ложность
    public static void IsFalse(bool condition)
    {
        if (condition) throw new MyAssertException("Condition is True, but expected False.");
    }

    // 4. Проверка на null
    public static void IsNull(object? obj)
    {
        if (obj != null) throw new MyAssertException("Expected Null, but object is not null.");
    }

    // 5. Проверка на НЕ null
    public static void IsNotNull(object? obj)
    {
        if (obj == null) throw new MyAssertException("Expected Not Null, but object is null.");
    }

    // 6. Содержит ли коллекция элемент
    public static void Contains(object expected, IEnumerable collection)
    {
        var found = false;
        foreach (var item in collection)
        {
            if (Equals(expected, item))
            {
                found = true;
                break;
            }
        }
        if (!found) throw new MyAssertException($"Collection does not contain expected element: {expected}");
    }

    // 7. Проверка типа объекта
    public static void IsInstanceOf<T>(object obj)
    {
        if (obj is not T)
            throw new MyAssertException($"Object is not instance of {typeof(T).Name}. Actual type: {obj.GetType().Name}");
    }

    // 8. Сравнение чисел (Больше)
    public static void GreaterThan(int val, int limit)
    {
        if (val <= limit) throw new MyAssertException($"{val} is not greater than {limit}");
    }

    // 9. Проверка начала строки
    public static void StartsWith(string prefix, string? actual)
    {
        if (actual == null || !actual.StartsWith(prefix))
            throw new MyAssertException($"String '{actual ?? "null"}' does not start with '{prefix}'");
    }

    // 10. Проверка на пустую коллекцию
    public static void IsEmpty(IEnumerable collection)
    {
        if (collection.Cast<object>().Any())
            throw new MyAssertException("Collection is not empty.");
    }
}