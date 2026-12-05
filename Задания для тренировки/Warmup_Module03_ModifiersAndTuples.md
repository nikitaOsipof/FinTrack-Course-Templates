# Тренировочное задание к Модулю 3: Управление памятью, модификаторы параметров (ref, out, in, по значению) и Кортежи

## Предметная область: Финтех / Оптимизация мультивалютного расчетного ядра

### 💼 Бизнес-задача
Высоконагруженная биллинговая платформа проводит миллионы расчетных операций обмена валюты в секунду. Архитектурный комитет требует оптимизировать выделение памяти в стеке (Stack). Необходимо исключить избыточное копирование тяжелых 16-байтовых значимых типов `decimal` при передаче входных объемов, но оставить легковесные типы (такие как `double`) для передачи курсов валют стандартным копированием по значению.

Также требуется реализовать альтернативный синтаксис на базе чистых функций и именованных кортежей (`ValueTuple`) для модулей аналитики, где не требуется прямая модификация состояния счетов в стеке.

---

### 🎯 Постановка задачи
В проекте разминок (`Module01_Warmup`) внутри файла `Warmup_Module03_ModifiersAndTuples.cs` реализовать два статических метода обмена валюты в классе `CurrencyProcessor`:
1. Метод `TryExchangeWithModifiers` — демонстрирует все 4 типа параметров: `ref` для изменения балансов, `in` для оптимизации передачи тяжелого `decimal`, `double` по значению (легковесный тип) и `out` для возврата результатов.
2. Метод `CalculateExchangeWithTuple` — выполняет чистый расчет, принимая все параметры по значению, и возвращает именованный кортеж результатов.

---

### 📋 Чек-лист требований к выполнению (Критерии приемки)
* [ ] **Режим компиляции:** Проект компилируется с выключенным режимом `<Nullable>disable</Nullable>`, соответствующим началу курса.
* [ ] **Часть 1 (Все виды модификаторов):**
  * Метод `TryExchangeWithModifiers` принимает по ссылке (**`ref`**) балансы `sourceBalance` и `targetBalance`.
  * Входная сумма обмена `amount` передается по ссылке только для чтения (**`in decimal`**) для оптимизации (16 байт) [1.10].
  * Курс обмена `rate` передается **по значению** (**`double`**), так как тип занимает 8 байт и эффективно копируется процессором за 1 такт [1.10].
  * Рассчитанная комиссия (1.5%) и сумма зачисления возвращаются через выходные параметры (**`out decimal`**).
* [ ] **Часть 2 (Функциональный подход с кортежем):**
  * Метод `CalculateExchangeWithTuple` принимает все параметры строго по значению (копии) и возвращает именованный кортеж: `(bool IsSuccess, decimal SystemFee, decimal TargetAmount, decimal LeftoverBalance)`.

---

### 🛠️ Стартовый шаблон кода (`Warmup_Module03_ModifiersAndTuples.cs`)

```csharp
using System;

namespace Module01_Warmup;

public static class CurrencyProcessor
{
    // === ЧАСТЬ 1: Метод, объединяющий ref, in, out и передачу по значению ===
    public static bool TryExchangeWithModifiers(
        ref decimal sourceBalance, 
        ref decimal targetBalance, 
        in decimal amount, 
        double rate, // Передача по значению (копирование 8 байт)
        out decimal fee, 
        out decimal convertedAmount)
    {
        // TODO: 1. Рассчитать fee (1.5% от amount) и convertedAmount (amount / (decimal)rate).
        // TODO: 2. Проверить овердрафт: если (amount + fee > sourceBalance), сбросить out в 0m и вернуть false.
        // TODO: 3. Если денег хватает, уменьшить sourceBalance, увеличить targetBalance и вернуть true.

        fee = 0m;
        convertedAmount = 0m;
        return false;
    }

    // === ЧАСТЬ 2: Метод, возвращающий именованный Кортеж ===
    public static (bool IsSuccess, decimal SystemFee, decimal TargetAmount, decimal LeftoverBalance) CalculateExchangeWithTuple(
        decimal sourceBalance, 
        decimal amount, 
        double rate)
    {
        // TODO: 4. Реализовать чистый расчет без ref/in/out. Упаковать результаты в круглые скобки и вернуть.
        return (false, 0m, 0m, sourceBalance);
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Управление памятью: все типы параметров и Tuples";

        double currentExchangeRate = 95.5; // Тип double (8 байт)

        // Данные для Теста №1
        decimal rub1 = 15000m;
        decimal usd1 = 0m;

        Console.WriteLine("=== ТЕСТ 1: Использование модификаторов параметров ===");
        if (CurrencyProcessor.TryExchangeWithModifiers(ref rub1, ref usd1, 9550m, currentExchangeRate, out decimal fee1, out decimal conv1))
        {
            Console.WriteLine($"[OUT] Успех! Комиссия (out): {fee1:N2} ₽, Зачислено (out): {conv1:N2}");
            Console.WriteLine($"Счета в Main обновлены -> RUB: {rub1:N2} ₽, USD: {usd1:N2}");
        }

        Console.WriteLine("\n------------------------------------------------\n");

        // Данные для Теста №2
        decimal rub2 = 15000m;
        decimal usd2 = 0m;

        Console.WriteLine("=== ТЕСТ 2: Использование именованного кортежа ===");
        var result = CurrencyProcessor.CalculateExchangeWithTuple(rub2, 9550m, currentExchangeRate);
        
        if (result.IsSuccess)
        {
            rub2 = result.LeftoverBalance;
            usd2 += result.TargetAmount;
            Console.WriteLine($"[TUPLE] Успех! Комиссия: {result.SystemFee:N2} ₽, Зачислено: {result.TargetAmount:N2}");
            Console.WriteLine($"Счета в Main обновлены -> RUB: {rub2:N2} ₽, USD: {usd2:N2}");
        }

        Console.ReadLine();
    }
}
```
