using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // 1. Створюємо список із 5 елементів
        List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };

        Console.WriteLine("=== Ручний обхід через Enumerator ===");
        // 2. Ручний цикл із GetEnumerator/MoveNext/Current/Dispose
        using (var enumerator = numbers.GetEnumerator())
        {
            while (enumerator.MoveNext())
            {
                int current = enumerator.Current;
                Console.WriteLine(current);
            }
        }

        Console.WriteLine("\n=== foreach обхід ===");
        // 3. foreach обхід
        foreach (int n in numbers)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine("\n=== foreach + спроба змінити список ===");
        try
        {
            foreach (int n in numbers)
            {
                Console.WriteLine(n);
                // 4. Під час foreach пробуємо змінити колекцію
                numbers.Add(999);
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Отримали виняток: {ex.GetType().Name} - {ex.Message}");
        }

        Console.WriteLine("\n=== Безпечний обхід через знімок (ToArray) ===");
        // 5а. Безпечний обхід через копію
        foreach (int n in numbers.ToArray())
        {
            Console.WriteLine(n);
            // Тепер можна безпечно змінювати оригінал
            numbers.Add(n * 2);
        }

        Console.WriteLine("\n=== Безпечний обхід через індексний цикл for ===");
        // 5б. Безпечний варіант через індексний for
        for (int i = 0; i < numbers.Count; i++)
        {
            Console.WriteLine(numbers[i]);
            // можна навіть додавати елементи
            if (i == 2) numbers.Add(777);
        }

        Console.WriteLine("\n=== Результуючий список ===");
        Console.WriteLine(string.Join(", ", numbers));
    }
}
