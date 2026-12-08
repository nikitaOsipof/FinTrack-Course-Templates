using System;

namespace Module01_Warmup;

public class ArithmeticProgression
{
    // TODO: 1. Объявить два приватных поля для чтения: 
    // private readonly int _start;
    // private readonly int _step;

    // TODO: 2. Написать конструктор, принимающий start и step для инициализации полей

    /// <summary>
    /// Генерирует массив элементов арифметической прогрессии.
    /// </summary>
    public int[] Generate(int count)
    {
        // TODO: 3. Проверить, что count > 0. Если <= 0, вернуть пустой массив Array.Empty<int>().
        
        // TODO: 4. Создать массив int[] result размером count.
        
        // TODO: 5. Написать цикл for, который заполнит массив result.
        // Первый элемент равен _start, каждый следующий увеличивается на _step.

        // TODO: 6. Вернуть заполненный массив.
        return Array.Empty<int>();
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Мой первый класс: Арифметическая прогрессия";

        Console.WriteLine("=== ТЕСТ 1: Прогрессия с ростом (Старт: 2, Шаг: 3) ===");
        // TODO: 7. Создать первый объект класса ArithmeticProgression через new.
        ArithmeticProgression prog1 = null!; // Замените на вызов конструктора
        
        // TODO: 8. Вызвать метод Generate(5) и вывести полученный массив в консоль через string.Join.


        Console.WriteLine("\n------------------------------------------------\n");


        Console.WriteLine("=== ТЕСТ 2: Убывающая прогрессия (Старт: 10, Шаг: -2) ===");
        // TODO: 9. Создать второй объект класса с другими параметрами.
        // TODO: 10. Вызвать метод Generate(6) и убедиться, что у него свои, независимые вычисления в куче.

        Console.ReadLine();
    }
}