# Тренировочное задание к Модулю 4: Модификаторы параметров vs Кортежи

## Предметная область: Финтех / Сервис мультивалютной конвертации

### 💼 Бизнес-задача
Архитектурный комитет финтех-платформы проводит ревизию расчетных модулей. Исторический код, использующий выходные параметры (`out`), признан избыточным для сценариев, где не требуется прямая модификация переменных в стеке. 

Вам поручено провести сравнительный рефакторинг: реализовать алгоритм обмена валюты двумя способами — классическим (через `ref` и `out`) и современным (через возвращаемые кортежи `ValueTuple`), оценив читаемость и лаконичность кода.

---

### 🎯 Постановка задачи
В проекте разминок (`Module01_Warmup`) внутри файла `Program_Warmup_Tuples.cs` реализовать два статических метода обмена валюты в классе `CurrencyProcessor`:
1. Метод `TryExchangeWithOut` — использует `ref` для изменения балансов и `out` для возврата комиссии и суммы зачисления.
2. Метод `CalculateExchangeWithTuple` — выполняет чистый расчет без изменения входящих балансов и возвращает все результаты одновременно в виде единой структуры — **кортежа**.

---

### 📋 Чек-лист требований к выполнению (Критерии приемки)
* [ ] **Часть 1 (Классический подход с `out`):**
  * Метод `TryExchangeWithOut` должен принимать по ссылке (`ref`) балансы `source` и `target`, а также входную сумму и курс.
  * Рассчитать комиссию 1.5% и сумму зачисления. Вернуть их через `out decimal fee` и `out decimal converted`.
  * Если средств на `source` с учетом комиссии мало — вернуть `false` (параметры `out` сбросить в `0m`), иначе изменить балансы «на месте» и вернуть `true`.
* [ ] **Часть 2 (Современный подход с кортежем):**
  * Метод `CalculateExchangeWithTuple` должен принимать параметры строго **по значению** (копии): `decimal sourceBalance`, `decimal amount`, `decimal rate`. Он *не должен* менять переменные в `Main` напрямую.
  * Метод должен возвращать именованный кортеж: `(bool Success, decimal Fee, decimal Converted, decimal NewSourceBalance)`.
  * Вся логика валидации и расчетов остается прежней, но метод упаковывает все результаты в круглые скобки `return (success, fee, converted, newSource);`.
* [ ] **Сравнительный анализ в `Main`:** Вызвать оба метода, протестировать сценарии успеха и овердрафта, зафиксировать разницу в синтаксисе вызова.

---

### 🛠️ Стартовый шаблон кода (`Warmup_Module04_ModifiersAndTuples.cs`)

```csharp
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
            Console.WriteLine($"[OUT] Успех. Комиссия: {fee1:N2} ₽, Зачислено: {conv1:N2}$");
            Console.WriteLine($"Балансы в Main изменены -> RUB: {rub1:N2} ₽, USD: {usd1:N2}$");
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
```
