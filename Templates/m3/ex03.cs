using System;

namespace CardValidatorWarmup;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Пакет тестовых данных для верификации алгоритма
        string[] testCards = {
            "2200 7001 2345 6781", // Валидная карта Мир
            "4111 1111 1111 1111", // Валидная карта Visa
            "4111 1111 1111 1112", // Невалидная (ошибка контрольной цифры)
            "4111 1111 111A 1111"  // Невалидная (посторонний символ)
        };

        foreach (string card in testCards)
        {
            bool isValid = IsValidCardNumber(card);
            Console.WriteLine($"Анализ карты: {card,-22} -> {(isValid ? "VALID" : "INVALID")}");
        }
    }

    public static bool IsValidCardNumber(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber)) return false;

        // TODO: 1. Выполнить замену пробелов и дефисов через Replace.
        // TODO: 2. Проверить промышленный лимит длины номера (от 13 до 19 символов).
        // TODO: 3. Реализовать цикл for справа налево. Переводить char в int через разность кодировок (c - '0').
        // TODO: 4. Удваивать каждую вторую цифру. Если результат > 9, вычитать 9.
        // TODO: 5. Проверить, что итоговая сумма кратна 10 (sum % 10 == 0).

        return false;
    }
}
