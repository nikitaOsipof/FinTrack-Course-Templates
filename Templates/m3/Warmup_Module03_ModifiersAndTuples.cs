using System;

namespace Module01_Warmup;

public static class CurrencyProcessor
{
    // === ЧАСТЬ 1: Подход через ref и out ===
    public static bool TryExchangeWithOut(
        ref decimal sourceBalance,
        ref decimal targetBalance,
        decimal amount,
        decimal rate,
        out decimal fee,
        out decimal convertedAmount)
    {
        // TODO: Реализовать логику списания с ref и out (как в прошлом задании)
        fee = 0m;
        convertedAmount = 0m;
        return false;
    }

    // === ЧАСТЬ 2: Современный подход через Кортеж (Tuple) ===
    // Обратите внимание: метод принимает данные по значению и возвращает сразу 4 именованных поля
    public static (bool IsSuccess, decimal SystemFee, decimal TargetAmount, decimal LeftoverBalance) CalculateExchangeWithTuple(
        decimal sourceBalance,
        decimal amount,
        decimal rate)
    {
        const decimal FeePercent = 0.015m;

        // TODO: 1. Рассчитать SystemFee (1.5%) и TargetAmount (amount / rate).
        // TODO: 2. Проверить, превышает ли (amount + SystemFee) исходный sourceBalance.
        // TODO: 3. Если превышает — вернуть кортеж, где IsSuccess = false, а остальные поля = 0m.
        // TODO: 4. Если средств хватает — рассчитать LeftoverBalance (остаток) и вернуть заполненный кортеж.

        return (false, 0m, 0m, sourceBalance);
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Эволюция C#: ref/out против Кортежей";

        // Локальные счета для Теста №1 (Модификаторы)
        decimal rub1 = 15000m;
        decimal usd1 = 0m;
        decimal rate = 95.5m;

        Console.WriteLine("=== ТЕСТ 1: Использование ref и out ===");
        if (CurrencyProcessor.TryExchangeWithOut(ref rub1, ref usd1, 9550m, rate, out decimal fee1, out decimal conv1))
        {
            Console.WriteLine($"[OUT] Успех. Комиссия: {fee1:N2} ₽, Зачислено: {conv1:N2} $");
            Console.WriteLine($"Балансы в Main изменены -> RUB: {rub1:N2} ₽, USD: {usd1:N2} $");
        }

        Console.WriteLine("\n------------------------------------------------\n");

        // Локальные счета для Теста №2 (Кортежи)
        decimal rub2 = 15000m;
        decimal usd2 = 0m;

        Console.WriteLine("=== ТЕСТ 2: Использование именованного кортежа ===");

        // TODO: 5. Вызвать метод CalculateExchangeWithTuple, передав значения rub2, 9550m, rate.
        // Принять результат в одну переменную-кортеж (через var) или деконструировать её.
        // TODO: 6. На основе флага IsSuccess обновить переменные rub2 и usd2 вручную в Main и вывести отчет.

        Console.ReadLine();
    }
}