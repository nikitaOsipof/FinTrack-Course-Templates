using System;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        // Лимитированная память локального журнала MVP
        const int MaxTransactions = 100;
        decimal[] amounts = new decimal[MaxTransactions];
        bool[] isIncome = new bool[MaxTransactions];
        string[] categories = new string[MaxTransactions];
        string[] descriptions = new string[MaxTransactions];
        
        int transactionCount = 0;
        decimal currentBalance = 0m;

        bool isRunning = true;
        while (isRunning)
        {
            Console.Clear();
            Console.WriteLine("=== Локальный журнал транзакций FinTrack CLI ===");
            Console.WriteLine($"Текущий остаток по счету: {currentBalance:N2} ₽");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("1. Зафиксировать транзакцию");
            Console.WriteLine("2. Вывести полную ведомость истории");
            Console.WriteLine("3. Контекстный поиск по примечаниям");
            Console.WriteLine("0. Завершить сессию");
            Console.Write("\nВыберите пункт меню: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    // TODO: Проверить лимит transactionCount < MaxTransactions.
                    // TODO: Считать параметры транзакции, записать в массивы по индексу transactionCount.
                    // TODO: Обновить currentBalance и увеличить transactionCount на 1.
                    break;
                case "2":
                    // TODO: Оформить вывод истории в виде аккуратной таблицы циклом от 0 до transactionCount.
                    Console.ReadLine();
                    break;
                case "3":
                    // TODO: Запросить ключевое слово. Найти совпадения в массиве descriptions без учета регистра букв.
                    Console.ReadLine();
                    break;
                case "0":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Ошибка: неизвестный пункт меню. Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
