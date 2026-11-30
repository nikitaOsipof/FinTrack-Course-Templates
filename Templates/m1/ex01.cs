using System;
using System.Globalization;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        // Настройка кодировки для корректного вывода символа рубля и кириллицы
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "FinTrack MVP v0.1 — Расчетное ядро";

        Console.WriteLine("=== Финансовое ядро FinTrack MVP ===\n");

        Console.Write("Введите стартовый остаток по счету (руб.): ");
        string balanceInput = Console.ReadLine();

        // Практикум студента: заменить Parse на безопасный decimal.TryParse с проверкой на отрицательное число
        decimal currentBalance = decimal.Parse(balanceInput, CultureInfo.InvariantCulture);

        Console.WriteLine($"Текущий баланс инициализирован: {currentBalance:N2} ₽\n");

        // TODO: 1. Запросить параметры транзакции: тип (1 - Начисление, 2 - Списание), сумму, категорию и примечание.
        // TODO: 2. Выполнить валидацию ввода (сумма должна быть строго больше нуля).
        // TODO: 3. Пересчитать остаток на счете и вывести официальный финансовый чек на экран.

        Console.WriteLine("\nДля завершения работы MVP нажмите Enter...");
        Console.ReadLine();
    }
}
