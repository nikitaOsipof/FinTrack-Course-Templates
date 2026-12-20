# Программирование на C#: Методическое руководство по разработке сквозного проекта «Персональный финансовый трекер» (FinTrack CLI)

Лучшим способом показать, как язык C# и архитектурные подходы помогают справляться с ростом сложности приложения, является сквозной проект, когда код развивается от занятия к занятию, становится понятно, зачем нужны интерфейсы, дженерики, LINQ и другие элементы языка. В качестве сквозного проекта для консольной разработки в этом руководстве рассматривается **«Персональный финансовый трекер» (FinTrack CLI)**. Эта предметная область понятна каждому, в ней естественно возникают разные типы данных, расчеты, аналитика, сохранение истории и внешние API.

* **Модули 1–4**: основы понимания структуры проекта с четко очерченными рамками, внутри которых нужно писать базовые алгоритмы руками.
* **Модули 5–10**: реализация архитектуры приложения, потребуется самостоятельно связывать интерфейсы, проектировать фабрики, настраивать полиморфную сериализацию и писать асинхронные потоки, опираясь на базу первой половины курса.

---

## Указания для выполнения практических заданий

Шаблоны для выполнения практических заданий находятся в папке `Templates` в папках `m1`, `m2` … `m10`, соответствующих заданиям каждого модуля. Требуется их изучить и дополнить согласно заданию модуля.

### Порядок действий (Visual Studio 2022/2026)

1. **На Занятии 1**: откройте Visual Studio, нажмите **Создать проект -> Консольное приложение (Console App)**, назовите решение `FinTrack`, а проект — `FinTrack`.
2. **Связь с Git**: прямо в студии нажмите **Git -> Создать репозиторий Git**, сделайте его `Private` и опубликуйте к себе на GitHub. Добавьте преподавателя в **Collaborators** — `nikitaOsipof`.
3. **Использование шаблонов преподавателя**:
   * Зайдите в репозиторий преподавателя на GitHub через браузер.
   * Откройте папку `m1`, скопируйте содержимое исходного файла упражнения.
   * Вернитесь в студию, вставьте этот код в свой файл реализации и выполните задание.
4. **Развитие архитектуры**: на следующих занятиях (например, в Модуле 5) создавайте в проекте папки по слоям (`Models`, `Factories`, `Services`, `Diagnostics`, `Events`, `Storage`), копируйте шаблоны интерфейсов и классов и интегрируйте их в общий проект.

### Целевая структура решения `FinTrack`

```text
FinTrack/
├── FinTrack.sln                  # Файл решения (Solution)
├── FinTrack/                     # Основной проект приложения
│   ├── FinTrack.csproj           # Файл настроек (здесь включается <Nullable>)
│   ├── Program.cs                # Точка входа (главное меню и цикл)
│   ├── Models/                   # Сущности данных и стратегии
│   │   ├── Account.cs            # Класс счета (Композиция со Стратегией)
│   │   ├── Transaction.cs        # Класс транзакции (enum внутри или рядом)
│   │   └── IWithdrawalStrategy.cs# Интерфейс и реализации стратегий списания
│   ├── Models/Decorators/        # Паттерн Декоратор
│   │   ├── AccountDecorator.cs   # Базовый абстрактный декоратор
│   │   └── BankCardDecorator.cs  # Декоратор карты (Валидация по Луну)
│   ├── Factories/                # Паттерн Фабрика
│   │   └── AccountStrategyFactory.cs # Создание стратегий счетов
│   ├── Storage/                  # Контракты и репозитории (Generics)
│   │   ├── IEntity.cs            # Маркер сущности с Id
│   │   └── InMemoryRepository.cs # Обобщенный репозиторий в памяти
│   ├── Services/                 # Бизнес-логика и сервисы
│   │   ├── AnalyticsService.cs   # Отчеты на LINQ
│   │   ├── CurrencyRateService.cs# Асинхронная сеть (HttpClient)
│   │   ├── JsonStorageService.cs # Запись/чтение файлов JSON
│   │   └── SmsAlertService.cs    # Подписчик на события низкого баланса
│   ├── Diagnostics/              # Обработка ошибок и логирование
│   │   ├── FileLogger.cs         # Логгер с интерфейсом IDisposable
│   │   └── Exceptions.cs         # Кастомные исключения (Луна, баланс)
│   └── Events/                   # Аргументы событий
│       └── TransactionEventArgs.cs
└── Module01_Warmup/              # Второй проект в решении для разминок
    ├── Module01_Warmup.csproj
    └── Program.cs                # Изолированный алгоритм Луна (Модуль 3)
```

> **Обратите внимание**: вместо папок по дням занятий или модулям, в Обозревателе решений (*Solution Explorer*) формируется структура, распределенная по слоям архитектуры (доменам) приложения.

---

## Модуль 1. Прототипирование ядра расчетов

**Бизнес-задача.** Финтех-стартап разрабатывает MVP (минимально жизнеспособный продукт) для персонального учета финансов. Заказчику требуется проверить базовую математическую модель системы: умеет ли программа корректно инициализировать баланс кошелька, проводить одну изолированную операцию и выводить отчетность.

### Постановка задачи
1. Реализовать консольный модуль, который запрашивает у пользователя стартовый остаток по счету (баланс).
2. Принять параметры одной транзакции: сумму, тип движения средств (начисление/списание), текстовую категорию и примечание.
3. Выполнить арифметический пересчет остатка, защитить ввод от некорректных символов при помощи `decimal.TryParse` и вывести итоговый финансовый чек, отформатированный по стандарту денежных сумм (`:N2`).

### Стартовый шаблон кода (`Templates/m1/ex01.cs`)
Настройки проекта: `<Nullable>disable</Nullable>`

```csharp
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

        Console.WriteLine("=== Финансовое ядро FinTrack MVP ===
");

        Console.Write("Введите стартовый остаток по счету (руб.): ");
        string balanceInput = Console.ReadLine();

        // Задание: заменить Parse на безопасный decimal.TryParse с проверкой на отрицательное число
        decimal currentBalance = decimal.Parse(balanceInput, CultureInfo.InvariantCulture);

        Console.WriteLine($"Текущий баланс инициализирован: {currentBalance:N2} ₽
");

        // TODO: 1. Запросить параметры транзакции: тип (1 - Начисление, 2 - Списание), сумму, категорию и примечание.
        // TODO: 2. Выполнить валидацию ввода (сумма должна быть строго больше нуля).
        // TODO: 3. Пересчитать остаток на счете и вывести официальный финансовый чек на экран.

        Console.WriteLine("
Для завершения работы MVP нажмите Enter...");
        Console.ReadLine();
    }
}
```

---

## Модуль 2. Проектирование локального журнала транзакций

**Бизнес-задача.** Заказчик расширяет требования: система должна поддерживать непрерывный учет множества операций в рамках одной сессии работы программы. Пользователь должен иметь возможность управлять историей действий через интерактивный интерфейс командной строки (CLI) и выполнять поиск по архиву данных.

### Постановка задачи
1. Организовать циклическую работу программы через интерактивное меню командной строки.
2. Хранение истории транзакций реализовать в памяти устройства, используя структуру из 4 параллельных индексированных массивов фиксированной емкости (лимит — 100 записей).
3. Внедрить в меню бизнес-функции: внесение новой транзакции (с автоматическим пересчетом текущего остатка счета), вывод полной таблицы истории операций и модуль контекстного поиска по архиву описаний без учета регистра букв.
4. Реализовать защиту приложения от падения при переполнении лимита памяти.

> **Справка: «параллельные массивы» (parallel arrays)** — массивы лежат в памяти независимо друг от друга, но строго синхронизированы по индексам `i` (например, `amounts[3]`, `categories[3]`, `descriptions[3]` описывают 4-ю транзакцию).

### Стартовый шаблон кода (`Templates/m2/ex02.cs`)
Настройки проекта: `<Nullable>disable</Nullable>`

```csharp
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
            Console.Write("
Выберите пункт меню: ");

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
```

---

## Модуль 3. Разработка автономного криптографического валидатора

**Бизнес-задача.** При подготовке к интеграции с банковским сектором компании требуется независимый модуль проверки подлинности номеров пластиковых карт. Алгоритм должен отсекать случайные опечатки пользователей и защищать систему от отправки неверных запросов на платежные шлюзы.

### Постановка задачи
1. В отдельном вспомогательном проекте решения (`Module01_Warmup`) разработать изолированный сервисный метод `IsValidCardNumber`.
2. Метод должен очищать строковый номер карты от пробелов и дефисов и проводить валидацию по стандарту ISO/IEC 7812 (алгоритм Луна).
3. Реализовать алгоритм в императивном стиле на базе циклов и посимвольного анализа (`char`) без использования LINQ.

### Стартовый шаблон кода (`Templates/m3/ex03.cs`)
Настройки проекта: `<Nullable>disable</Nullable>`

```csharp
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
```

---

## Модуль 4.1. Объектное моделирование и инкапсуляция домена

**Бизнес-задача.** Проект «задыхается» в рамках процедурного кода и параллельных массивов. Заказчик требует перевести ядро системы на ООП и активировать режим `<Nullable>enable</Nullable>` в файле `.csproj`.

### Постановка задачи
1. Ликвидировать параллельные массивы.
2. Спроектировать класс `Transaction` (`Guid Id`, `DateTime Date`, `TransactionType Type`, `Category`, `Description`, `Amount` с запретом значений `<= 0`).
3. Спроектировать класс `Account`, скрывающий `List<Transaction>` и защищающий баланс (`private set`).

### Стартовые шаблоны кода (`Templates/m4`)

**Файл `Models/Transaction.cs`:**
```csharp
using System;

namespace FinTrack.Models;

public enum TransactionType { Income, Expense }

public class Transaction
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime Date { get; init; } = DateTime.Now;
    public TransactionType Type { get; set; }
    public string Category { get; set; } = "Разное";
    public string Description { get; set; } = string.Empty;

    private decimal _amount;
    public decimal Amount
    {
        get => _amount;
        set
        {
            if (value <= 0) 
                throw new ArgumentException("Сумма транзакции должна быть строго больше нуля.");
            _amount = value;
        }
    }

    public Transaction(TransactionType type, decimal amount, string category, string description)
    {
        Type = type;
        Amount = amount;
        Category = string.IsNullOrWhiteSpace(category) ? "Разное" : category;
        Description = description;
    }
}
```

**Файл `Models/Account.cs`:**
```csharp
using System;
using System.Collections.Generic;

namespace FinTrack.Models;

public class Account
{
    private readonly List<Transaction> _transactions = new();
    public string Title { get; set; }
    public decimal Balance { get; private set; }

    public Account(string title, decimal initialBalance)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Основной счет" : title;
        Balance = initialBalance;
    }

    public void AddTransaction(Transaction transaction)
    {
        if (transaction == null) return;
        // TODO: 1. Добавить входящую транзакцию во внутренний список _transactions.
        // TODO: 2. На основе типа транзакции (Income/Expense) пересчитать текущий Balance счета.
    }

    public IReadOnlyList<Transaction> GetHistory() => _transactions.AsReadOnly();
}
```

### Сценарий и пример проверки в `Program.cs`
1. Полностью удалите код с параллельными массивами из Модуля 2.
2. Создайте экземпляр `Account` (`10 000 ₽`), добавьте пополнение и расход через `AddTransaction()`.
3. Проверьте валидацию суммы (`<= 0`) в блоке `try-catch` и выведите историю из `GetHistory()`.

```csharp
using System;
using FinTrack.Models;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Проверка Модуля 4.1: Инкапсуляция ===
");

        var account = new Account("Основной кошелек", 10000m);
        Console.WriteLine($"Создан счет '{account.Title}', стартовый баланс: {account.Balance:N2} ₽");

        account.AddTransaction(new Transaction(TransactionType.Income, 5000m, "Зарплата", "Аванс"));
        account.AddTransaction(new Transaction(TransactionType.Expense, 1250m, "Продукты", "Супермаркет"));

        try
        {
            var invalidTx = new Transaction(TransactionType.Expense, -500m, "Ошибка", "Неверная сумма");
            account.AddTransaction(invalidTx);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"[Ожидаемая ошибка валидации]: {ex.Message}");
        }

        Console.WriteLine($"
Итоговый баланс: {account.Balance:N2} ₽");
        foreach (var tx in account.GetHistory())
        {
            string sign = tx.Type == TransactionType.Income ? "+" : "-";
            Console.WriteLine($"[{tx.Date:HH:mm:ss}] {tx.Category,-12} | {sign}{tx.Amount:N2} ₽ | {tx.Description}");
        }
    }
}
```

---

## Модуль 4.2. Объектное моделирование и внедрение наследования

**Бизнес-задача.** Требуется поддержка двух типов счетов: дебетового (запрет ухода в минус) и кредитного (лимит овердрафта `50 000 ₽` с удержанием комиссии `1%` при уходе в минус).

### Стартовые шаблоны кода

**Файл `Models/AccountB.cs` (Базовый класс):**
```csharp
using System;
using System.Collections.Generic;

namespace FinTrack.Models;

public class Account
{
    private readonly List<Transaction> _transactions = new();
    public string Title { get; set; }
    public decimal Balance { get; protected set; }

    public Account(string title, decimal initialBalance)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Базовый счет" : title;
        Balance = initialBalance;
    }

    public virtual bool Withdraw(decimal amount)
    {
        if (amount <= 0) return false;
        Balance -= amount;
        return true;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0) Balance += amount;
    }

    public IReadOnlyList<Transaction> GetHistory() => _transactions.AsReadOnly();
}
```

**Файл `Models/DebitAccount.cs`:**
```csharp
namespace FinTrack.Models;

public class DebitAccount : Account
{
    public DebitAccount(string title, decimal initialBalance) : base(title, initialBalance) { }

    public override bool Withdraw(decimal amount)
    {
        if (amount <= 0) return false;
        // TODO: Если Balance - amount < 0, вернуть false. Иначе уменьшить Balance и вернуть true.
        return false;
    }
}
```

**Файл `Models/CreditAccount.cs`:**
```csharp
namespace FinTrack.Models;

public class CreditAccount : Account
{
    private const decimal CreditLimit = 50000m;
    private const decimal FeePercent = 0.01m;

    public CreditAccount(string title, decimal initialBalance) : base(title, initialBalance) { }

    public override bool Withdraw(decimal amount)
    {
        if (amount <= 0) return false;
        // TODO: Рассчитать остаток. Если уходит в минус — начислить комиссию 1% от amount.
        // TODO: Проверить лимит -CreditLimit. Обновить Balance и вернуть true/false.
        return false;
    }
}
```

### Сценарий и пример проверки в `Program.cs`
1. Создайте `DebitAccount` (`5 000 ₽`) и `CreditAccount` (`0 ₽`).
2. Проверьте отказ при списании `6 000 ₽` с дебетового счета (`false`).
3. Спишите `10 000 ₽` с кредитного счета (итог `-10 100 ₽`) и проверьте блокировку при превышении `-50 000 ₽`.

```csharp
using System;
using FinTrack.Models;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Проверка Модуля 4.2: Наследование ===
");

        Account debit = new DebitAccount("Дебетовая карта", 5000m);
        Account credit = new CreditAccount("Кредитная карта", 0m);

        bool debitResult = debit.Withdraw(6000m);
        Console.WriteLine($"Списание 6 000 ₽ с дебетового: {(debitResult ? "Успех" : "Отказ")} | Баланс: {debit.Balance:N2} ₽");

        bool creditResult1 = credit.Withdraw(10000m);
        Console.WriteLine($"Списание 10 000 ₽ с кредитного: {(creditResult1 ? "Успех" : "Отказ")} | Баланс: {credit.Balance:N2} ₽");

        bool creditResult2 = credit.Withdraw(45000m);
        Console.WriteLine($"Списание 45 000 ₽ с кредитного: {(creditResult2 ? "Успех" : "Отказ")} | Баланс: {credit.Balance:N2} ₽");
    }
}
```

---

## Модуль 5. Паттерны «Стратегия» и «Фабричный метод»

**Бизнес-требование.** Тип счета должен уметь меняться на лету без создания нового объекта. Необходимо заменить жесткое наследование на композицию со стратегией `IWithdrawalStrategy` и фабрикой `AccountStrategyFactory`.

### Стартовые шаблоны кода (`Templates/m5`)

**Файл `Models/IWithdrawalStrategy.cs`:**
```csharp
namespace FinTrack.Models;

public interface IWithdrawalStrategy
{
    string StrategyName { get; }
    bool TryWithdraw(ref decimal balance, decimal amount);
}

public class StandardDebitStrategy : IWithdrawalStrategy
{
    public string StrategyName => "Дебетовый счет (без овердрафта)";

    public bool TryWithdraw(ref decimal balance, decimal amount)
    {
        // TODO: Проверить balance - amount >= 0. Уменьшить balance и вернуть true, иначе false.
        return false;
    }
}

public class CreditWithLimitStrategy : IWithdrawalStrategy
{
    public string StrategyName => "Кредитный счет (Лимит 50 000 ₽, Комиссия 1%)";

    public bool TryWithdraw(ref decimal balance, decimal amount)
    {
        // TODO: Посчитать новый баланс; если < 0, вычесть 1% от amount; проверить лимит -50 000 ₽.
        return false;
    }
}
```

**Файл `Models/Account.cs`:**
```csharp
using System;

namespace FinTrack.Models;

public class Account
{
    public string Title { get; set; }
    public decimal Balance { get; private set; }
    public IWithdrawalStrategy WithdrawalStrategy { get; private set; }

    public Account(string title, decimal initialBalance, IWithdrawalStrategy strategy)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Новый счет" : title;
        Balance = initialBalance;
        WithdrawalStrategy = strategy;
    }

    public void ChangeStrategy(IWithdrawalStrategy newStrategy)
    {
        // TODO: Реализовать безопасную смену стратегии с проверкой на null
    }

    public bool Withdraw(decimal amount)
    {
        // TODO: Проверить amount > 0, передать tempBalance по ref в TryWithdraw и обновить Balance при успехе.
        return false;
    }
}
```

**Файл `Factories/AccountStrategyFactory.cs`:**
```csharp
using System;
using FinTrack.Models;

namespace FinTrack.Factories;

public static class AccountStrategyFactory
{
    public static IWithdrawalStrategy CreateStrategy(string choice)
    {
        // TODO: "1" -> StandardDebitStrategy, "2" -> CreditWithLimitStrategy, иначе ArgumentException
        throw new NotImplementedException();
    }
}
```

### Сценарий и пример проверки в `Program.cs`
1. Создайте единый счет `Account` с дебетовой стратегией (`"1"`).
2. Реализуйте консольное меню с пунктом «Изменить тип счета».
3. Проверьте отказ при списании сверх баланса, переключите стратегию на `"2"` и повторите списание.

```csharp
using System;
using System.Globalization;
using FinTrack.Factories;
using FinTrack.Models;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var account = new Account("Универсальный счет", 2000m, AccountStrategyFactory.CreateStrategy("1"));

        while (true)
        {
            Console.WriteLine($"
=== Счет: {account.Title} | Баланс: {account.Balance:N2} ₽ ===");
            Console.WriteLine($"Стратегия: {account.WithdrawalStrategy.StrategyName}");
            Console.WriteLine("1. Пополнить счет");
            Console.WriteLine("2. Списать средства");
            Console.WriteLine("3. Изменить тип счета (стратегию)");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            string? choice = Console.ReadLine();
            if (choice == "0") break;

            switch (choice)
            {
                case "1":
                    Console.Write("Сумма пополнения: ");
                    if (decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal dep) && dep > 0)
                        account.Deposit(dep);
                    break;
                case "2":
                    Console.Write("Сумма списания: ");
                    if (decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal wit))
                    {
                        bool ok = account.Withdraw(wit);
                        Console.WriteLine(ok ? "Операция выполнена." : "Отказ: недостаточно средств или превышен лимит.");
                    }
                    break;
                case "3":
                    Console.Write("Выберите стратегию (1 - Дебетовая, 2 - Кредитная): ");
                    try
                    {
                        var newStrategy = AccountStrategyFactory.CreateStrategy(Console.ReadLine() ?? "");
                        account.ChangeStrategy(newStrategy);
                        Console.WriteLine("Стратегия успешно изменена на лету.");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                    break;
            }
        }
    }
}
```

---

## Модуль 6. Коллекции и Generics

**Бизнес-требование.** Поддержка множества счетов через обобщенный репозиторий `InMemoryRepository<T>`, быстрый поиск по имени через `Dictionary<string, Account>` и выпуск виртуальных банковских карт через паттерн «Декоратор».

### Стартовые шаблоны кода (`Templates/m6`)

**Файл `Storage/IEntity.cs`:**
```csharp
using System;

namespace FinTrack.Storage;

public interface IEntity
{
    Guid Id { get; }
}
```

**Файл `Storage/InMemoryRepository.cs`:**
```csharp
using System;
using System.Collections.Generic;

namespace FinTrack.Storage;

public interface IRepository<T> where T : IEntity
{
    void Add(T item);
    T? GetById(Guid id);
    IReadOnlyList<T> GetAll();
    bool Remove(Guid id);
}

public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> _items = new();

    public void Add(T item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        // TODO: Проверить уникальность Id в _items. Если дубликат — ArgumentException.
    }

    public T? GetById(Guid id) => default; // TODO: Найти элемент по Id

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    public bool Remove(Guid id) => false; // TODO: Найти и удалить элемент по Id
}
```

**Файл `Models/Decorators/AccountDecorator.cs`:**
```csharp
namespace FinTrack.Models.Decorators;

public abstract class AccountDecorator : Account
{
    protected readonly Account BaseAccount;

    protected AccountDecorator(Account baseAccount) 
        : base(baseAccount.Title, baseAccount.Balance, baseAccount.WithdrawalStrategy)
    {
        BaseAccount = baseAccount;
    }
}
```

**Файл `Models/Decorators/BankCardDecorator.cs`:**
```csharp
using System;
using FinTrack.Diagnostics;

namespace FinTrack.Models.Decorators;

public class BankCardDecorator : AccountDecorator
{
    public string CardNumber { get; }

    public BankCardDecorator(Account baseAccount, string cardNumber) : base(baseAccount)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            throw new ArgumentException("Номер карты не может быть пустым.", nameof(cardNumber));

        string cleaned = cardNumber.Replace(" ", "").Replace("-", "");
        // TODO: Проверить cleaned алгоритмом Луна из Модуля 3 (в Модуле 7 при ошибке выбрасывать InvalidCardNumberException).
        CardNumber = cleaned;
    }

    public string GetMaskedNumber()
    {
        // TODO: Маскировать номер, оставив видимыми последние 4 цифры (например, **** **** **** 1111)
        return CardNumber;
    }
}
```

### Сценарий и пример проверки в `Program.cs`
1. Инициализируйте `InMemoryRepository<Account>` и `Dictionary<string, Account>`.
2. Создайте несколько счетов и добавьте их в оба хранилища.
3. Найдите счет в словаре, оберните в `BankCardDecorator` и выведите `GetMaskedNumber()`.

```csharp
using System;
using System.Collections.Generic;
using FinTrack.Factories;
using FinTrack.Models;
using FinTrack.Models.Decorators;
using FinTrack.Storage;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Проверка Модуля 6: Generics, Словарь и Декоратор ===
");

        IRepository<Account> repository = new InMemoryRepository<Account>();
        Dictionary<string, Account> accountLookup = new(StringComparer.OrdinalIgnoreCase);

        var mainAcc = new Account("Основной", 15000m, AccountStrategyFactory.CreateStrategy("1"));
        var creditAcc = new Account("Кредитка", 0m, AccountStrategyFactory.CreateStrategy("2"));

        repository.Add(mainAcc);
        accountLookup[mainAcc.Title] = mainAcc;

        repository.Add(creditAcc);
        accountLookup[creditAcc.Title] = creditAcc;

        if (accountLookup.TryGetValue("Основной", out Account? foundAccount))
        {
            var cardAccount = new BankCardDecorator(foundAccount, "4111 1111 1111 1111");
            Console.WriteLine($"К счету '{cardAccount.Title}' привязана карта: {cardAccount.GetMaskedNumber()}");
        }

        Console.WriteLine($"
Всего счетов в репозитории: {repository.GetAll().Count}");
    }
}
```

---

## Модуль 7. Исключения и управление ресурсами

**Бизнес-требование.** Отказ от возврата `bool` при ошибках списания: внедрение кастомных исключений `InsufficientFundsException` и `InvalidCardNumberException`, а также логирование ошибок в файл через `FileLogger` с реализацией `IDisposable`.

### Стартовые шаблоны кода (`Templates/m7`)

**Файл `Diagnostics/Exceptions.cs`:**
```csharp
using System;

namespace FinTrack.Diagnostics;

public class InsufficientFundsException : Exception
{
    public decimal CurrentBalance { get; }
    public decimal AttemptedAmount { get; }

    public InsufficientFundsException(string accountTitle, decimal balance, decimal amount)
        : base($"Невозможно списать {amount:N2} р. со счета '{accountTitle}'. Доступно всего: {balance:N2} р.")
    {
        CurrentBalance = balance;
        AttemptedAmount = amount;
    }
}

public class InvalidCardNumberException : Exception
{
    public string InvalidNumber { get; }

    public InvalidCardNumberException(string invalidNumber)
        : base($"Номер карты '{invalidNumber}' не прошел валидацию контрольной суммы по алгоритму Луна.")
    {
        InvalidNumber = invalidNumber;
    }
}
```

**Файл `Diagnostics/FileLogger.cs`:**
```csharp
using System;
using System.IO;

namespace FinTrack.Diagnostics;

public class FileLogger : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    public FileLogger(string filePath = "fintrack_errors.log")
    {
        // TODO: Открыть StreamWriter в режиме дозаписи (append: true)
        _writer = new StreamWriter(filePath, append: true);
    }

    public void LogError(string operationContext, Exception ex)
    {
        // TODO: Проверить _disposed; записать дату, контекст, тип исключения и ex.Message
    }

    public void Dispose()
    {
        // TODO: Освободить _writer и выставить _disposed = true
    }
}
```

### Сценарий и пример проверки в `Program.cs`
1. Оберните списание средств и выпуск карты в блоки `try-catch`.
2. Перехватите `InsufficientFundsException` и `InvalidCardNumberException`, запишите ошибки в лог через `using (var logger = new FileLogger())`.
3. Проверьте появление файла `fintrack_errors.log`.

```csharp
using System;
using FinTrack.Diagnostics;
using FinTrack.Factories;
using FinTrack.Models;
using FinTrack.Models.Decorators;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Проверка Модуля 7: Исключения и FileLogger ===
");

        var debitAccount = new Account("Зарплатный", 1000m, AccountStrategyFactory.CreateStrategy("1"));

        try
        {
            debitAccount.ProcessWithdrawal(5000m, "Покупки", "Тест превышения");
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"[Ошибка операции]: {ex.Message}");
            using var logger = new FileLogger();
            logger.LogError("Списание средств", ex);
        }

        try
        {
            var invalidCard = new BankCardDecorator(debitAccount, "4111 1111 1111 1112");
        }
        catch (InvalidCardNumberException ex)
        {
            Console.WriteLine($"[Ошибка выпуска карты]: {ex.Message}");
            using var logger = new FileLogger();
            logger.LogError("Выпуск банковской карты", ex);
        }

        Console.WriteLine("
Ошибки зафиксированы в файле fintrack_errors.log.");
    }
}
```

---

## Модуль 8. Паттерн «Наблюдатель» и аналитика LINQ

**Бизнес-требование.** СМС-оповещения при снижении баланса ниже `1 000 ₽` через события C# (`event`) и аналитические отчеты по расходам на LINQ без использования циклов `foreach`.

### Стартовые шаблоны кода (`Templates/m8`)

**Файл `Events/TransactionEventArgs.cs`:**
```csharp
using System;

namespace FinTrack.Events;

public class TransactionEventArgs : EventArgs
{
    public decimal Amount { get; }
    public string Description { get; }
    public string Category { get; }
    public bool IsExpense { get; }

    public TransactionEventArgs(decimal amount, string category, string description, bool isExpense)
    {
        Amount = amount;
        Category = category;
        Description = description;
        IsExpense = isExpense;
    }
}
```

**Файл `Services/SmsAlertService.cs`:**
```csharp
using System;
using FinTrack.Events;
using FinTrack.Models;

namespace FinTrack.Services;

public static class SmsAlertService
{
    public static void CheckBalanceAlert(object? sender, TransactionEventArgs e)
    {
        if (sender is Account account && account.Balance < 1000m)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"
[SMS-АЛЕРТ]: Внимание! Низкий остаток по счету '{account.Title}': {account.Balance:N2} {account.Currency}");
            Console.ResetColor();
        }
    }
}
```

**Файл `Services/AnalyticsService.cs`:**
```csharp
using System.Collections.Generic;
using System.Linq;
using FinTrack.Models;

namespace FinTrack.Services;

public class AnalyticsService
{
    public Dictionary<string, decimal> GetTopExpenseCategories(IEnumerable<Transaction> transactions, int topCount = 3)
    {
        // TODO: Where -> GroupBy -> OrderByDescending -> Take -> ToDictionary
        return transactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category)
            .Select(g => new { Category = g.Key, Total = g.Sum(t => t.Amount) })
            .OrderByDescending(x => x.Total)
            .Take(topCount)
            .ToDictionary(x => x.Category, x => x.Total);
    }

    public decimal GetAverageExpense(IEnumerable<Transaction> transactions)
    {
        var expenses = transactions.Where(t => t.Type == TransactionType.Expense);
        return expenses.Any() ? expenses.Average(t => t.Amount) : 0m;
    }
}
```

### Сценарий и пример проверки в `Program.cs`
1. Подпишите `SmsAlertService.CheckBalanceAlert` на событие `account.OnTransactionProcessed` через `+=`.
2. Проведите списание, снижающее баланс ниже `1 000 ₽`, и убедитесь в срабатывании красного уведомления.
3. Проверьте методы `AnalyticsService` на тестовой коллекции транзакций.

```csharp
using System;
using System.Collections.Generic;
using FinTrack.Factories;
using FinTrack.Models;
using FinTrack.Services;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Проверка Модуля 8: События и LINQ-аналитика ===
");

        var account = new Account("Повседневный", 1500m, AccountStrategyFactory.CreateStrategy("1"));
        account.OnTransactionProcessed += SmsAlertService.CheckBalanceAlert;

        // Списание, после которого баланс станет 700 ₽ (< 1000 ₽)
        account.ProcessWithdrawal(800m, "Транспорт", "Такси");

        var transactions = new List<Transaction>
        {
            new(TransactionType.Expense, 3500m, "Продукты", "Ашан"),
            new(TransactionType.Expense, 1500m, "Продукты", "Пятерочка"),
            new(TransactionType.Expense, 4200m, "Рестораны", "Ужин"),
            new(TransactionType.Expense, 900m, "Транспорт", "Метро"),
            new(TransactionType.Expense, 2100m, "Развлечения", "Кино"),
            new(TransactionType.Income, 50000m, "Зарплата", "Оклад")
        };

        var analytics = new AnalyticsService();
        Console.WriteLine("
Топ-3 категории расходов:");
        foreach (var item in analytics.GetTopExpenseCategories(transactions, 3))
        {
            Console.WriteLine($"- {item.Key}: {item.Value:N2} ₽");
        }

        Console.WriteLine($"Средний чек расходов: {analytics.GetAverageExpense(transactions):N2} ₽");
    }
}
```

---

## Модуль 9. Полиморфная JSON-сериализация

**Бизнес-требование.** Сохранение счетов, балансов и типов стратегий в файл `wallet_database.json` при выходе и автоматическое восстановление при запуске программы.

### Стартовые шаблоны кода (`Templates/m9`)

**Файл `Models/IWithdrawalStrategy.cs` (полиморфная разметка):**
```csharp
using System.Text.Json.Serialization;

namespace FinTrack.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$strategyType")]
[JsonDerivedType(typeof(StandardDebitStrategy), typeDiscriminator: "debit")]
[JsonDerivedType(typeof(CreditWithLimitStrategy), typeDiscriminator: "credit")]
public interface IWithdrawalStrategy
{
    string StrategyName { get; }
    bool TryWithdraw(ref decimal balance, decimal amount);
}
```

**Файл `Services/JsonStorageService.cs`:**
```csharp
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using FinTrack.Models;

namespace FinTrack.Services;

public class JsonStorageService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public JsonStorageService(string filePath = "wallet_database.json")
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions { WriteIndented = true };
    }

    public void SaveWalletState(IEnumerable<Account> accounts)
    {
        // TODO: Сериализовать accounts с _options и записать в _filePath
    }

    public List<Account> LoadWalletState()
    {
        // TODO: Если файл существует — десериализовать List<Account>, иначе вернуть пустой список
        return new List<Account>();
    }
}
```

### Сценарий и пример проверки в `Program.cs`
1. При старте загрузите счета через `LoadWalletState()`. Если список пуст — создайте дефолтные счета.
2. Измените баланс и вызовите `SaveWalletState()`.
3. Проверьте в `wallet_database.json` поле `"$strategyType"` и перезапустите приложение.

```csharp
using System;
using System.Collections.Generic;
using FinTrack.Factories;
using FinTrack.Models;
using FinTrack.Services;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Проверка Модуля 9: Полиморфный JSON ===
");

        var storage = new JsonStorageService("wallet_database.json");
        List<Account> accounts = storage.LoadWalletState();

        if (accounts.Count == 0)
        {
            Console.WriteLine("База данных не найдена. Инициализация новых счетов...");
            accounts.Add(new Account("Дебетовый", 10000m, AccountStrategyFactory.CreateStrategy("1")));
            accounts.Add(new Account("Кредитный", 0m, AccountStrategyFactory.CreateStrategy("2")));
        }
        else
        {
            Console.WriteLine($"Загружено счетов из JSON: {accounts.Count}");
        }

        accounts[0].Deposit(500m);

        foreach (var acc in accounts)
        {
            Console.WriteLine($"- {acc.Title} | Баланс: {acc.Balance:N2} ₽ | Тип: {acc.WithdrawalStrategy.StrategyName}");
        }

        storage.SaveWalletState(accounts);
        Console.WriteLine("
Состояние сохранено в wallet_database.json. Перезапустите программу для проверки.");
    }
}
```

---

## Модуль 10. Асинхронность и работа с сетью

**Бизнес-требование.** Поддержка мультивалютных счетов (`RUB`, `USD`, `EUR`) и асинхронный расчет общего капитала в рублях по официальному курсу ЦБ РФ с защитой по таймауту (5 секунд) и резервным курсом при сбоях сети.

### Согласованный класс `Models/Account.cs` (Итоговая версия для Модулей 8–10)
```csharp
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FinTrack.Diagnostics;
using FinTrack.Events;
using FinTrack.Storage;

namespace FinTrack.Models;

public class Account : IEntity
{
    private readonly List<Transaction> _transactions = new();

    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; }
    public string Currency { get; set; } = "RUB";
    public decimal Balance { get; private set; }
    public IWithdrawalStrategy WithdrawalStrategy { get; private set; }

    public event EventHandler<TransactionEventArgs>? OnTransactionProcessed;

    public Account(string title, decimal initialBalance, IWithdrawalStrategy strategy)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Новый счет" : title;
        Balance = initialBalance;
        WithdrawalStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    [JsonConstructor]
    public Account(Guid id, string title, string currency, decimal balance, IWithdrawalStrategy withdrawalStrategy)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Title = string.IsNullOrWhiteSpace(title) ? "Новый счет" : title;
        Currency = string.IsNullOrWhiteSpace(currency) ? "RUB" : currency;
        Balance = balance;
        WithdrawalStrategy = withdrawalStrategy ?? throw new ArgumentNullException(nameof(withdrawalStrategy));
    }

    public void ChangeStrategy(IWithdrawalStrategy newStrategy)
    {
        WithdrawalStrategy = newStrategy ?? throw new ArgumentNullException(nameof(newStrategy));
    }

    public void Deposit(decimal amount, string category = "Пополнение", string description = "Внесение средств")
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма пополнения должна быть строго больше нуля.", nameof(amount));

        Balance += amount;
        _transactions.Add(new Transaction(TransactionType.Income, amount, category, description));
        OnTransactionProcessed?.Invoke(this, new TransactionEventArgs(amount, category, description, isExpense: false));
    }

    public void ProcessWithdrawal(decimal amount, string category = "Расход", string description = "")
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма списания должна быть строго больше нуля.", nameof(amount));

        decimal tempBalance = Balance;
        if (!WithdrawalStrategy.TryWithdraw(ref tempBalance, amount))
        {
            throw new InsufficientFundsException(Title, Balance, amount);
        }

        Balance = tempBalance;
        _transactions.Add(new Transaction(TransactionType.Expense, amount, category, description));
        OnTransactionProcessed?.Invoke(this, new TransactionEventArgs(amount, category, description, isExpense: true));
    }

    public IReadOnlyList<Transaction> GetHistory() => _transactions.AsReadOnly();
}
```

### Стартовый шаблон кода `Services/CurrencyRateService.cs` (`Templates/m10`)
```csharp
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FinTrack.Services;

public class CurrencyRateService
{
    private readonly HttpClient _httpClient;
    private const string DailyCbrUrl = "https://www.cbr-xml-daily.ru/daily_json.js";

    public CurrencyRateService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<decimal> GetRateToRubAsync(string currencyCode, CancellationToken cancellationToken = default)
    {
        if (string.Equals(currencyCode, "RUB", StringComparison.OrdinalIgnoreCase))
            return 1.0m;

        // TODO: Выполнить _httpClient.GetAsync(DailyCbrUrl, cancellationToken), проверить EnsureSuccessStatusCode,
        // прочитать строку JSON и извлечь Value / Nominal из узла ["Valute"][currencyCode].
        throw new NotImplementedException();
    }
}
```

### Сценарий и пример проверки в `Program.cs`
1. Измените сигнатуру точки входа на `private static async Task Main(string[] args)`.
2. Создайте счета в валютах `RUB`, `USD`, `EUR`.
3. Оберните сетевой запрос в `CancellationTokenSource` с таймаутом `5` секунд и предусмотрите `catch` с резервными курсами.

```csharp
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FinTrack.Factories;
using FinTrack.Models;
using FinTrack.Services;

namespace FinTrack;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Проверка Модуля 10: Асинхронный запрос курсов ЦБ РФ ===
");

        var accounts = new List<Account>
        {
            new("Рублевый", 50000m, AccountStrategyFactory.CreateStrategy("1")) { Currency = "RUB" },
            new("Долларовый", 1000m, AccountStrategyFactory.CreateStrategy("1")) { Currency = "USD" },
            new("Евро", 500m, AccountStrategyFactory.CreateStrategy("1")) { Currency = "EUR" }
        };

        using var httpClient = new HttpClient();
        var rateService = new CurrencyRateService(httpClient);
        decimal totalRub = 0m;

        foreach (var acc in accounts)
        {
            decimal rate;
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                rate = await rateService.GetRateToRubAsync(acc.Currency, cts.Token);
                Console.WriteLine($"Курс {acc.Currency} -> RUB: {rate:N4}");
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                rate = acc.Currency switch { "USD" => 95m, "EUR" => 102m, _ => 1m };
                Console.WriteLine($"[Сбой сети: {ex.GetType().Name}]. Применен резервный курс для {acc.Currency}: {rate:N2}");
            }

            totalRub += acc.Balance * rate;
        }

        Console.WriteLine($"
Общий капитал по всем счетам в рублях: {totalRub:N2} ₽");
    }
}
```

---

## Эталонный финальный `Program.cs` (Итоговый проект FinTrack CLI)

Данный код объединяет все архитектурные слои курса: репозиторий и словарь (М6), фабрику и стратегии (М5), декоратор банковской карты (М6), обработку исключений и логирование в файл (М7), события и СМС-оповещения (М8), LINQ-аналитику (М8), полиморфное сохранение/загрузку в JSON (М9) и асинхронный расчет мультивалютного капитала (М10).

```csharp
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FinTrack.Diagnostics;
using FinTrack.Factories;
using FinTrack.Models;
using FinTrack.Models.Decorators;
using FinTrack.Services;
using FinTrack.Storage;

namespace FinTrack;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "FinTrack CLI — Персональный финансовый трекер";

        var storageService = new JsonStorageService("wallet_database.json");
        var analyticsService = new AnalyticsService();
        IRepository<Account> accountRepo = new InMemoryRepository<Account>();
        Dictionary<string, Account> accountMap = new(StringComparer.OrdinalIgnoreCase);
        List<Transaction> allTransactions = new();

        using var httpClient = new HttpClient();
        var currencyService = new CurrencyRateService(httpClient);

        List<Account> loadedAccounts = storageService.LoadWalletState();
        if (loadedAccounts.Count == 0)
        {
            var defaultAcc = new Account("Основной", 10000m, AccountStrategyFactory.CreateStrategy("1"))
            {
                Currency = "RUB"
            };
            loadedAccounts.Add(defaultAcc);
        }

        foreach (var acc in loadedAccounts)
        {
            acc.OnTransactionProcessed += SmsAlertService.CheckBalanceAlert;
            accountRepo.Add(acc);
            accountMap[acc.Title] = acc;
        }

        Account activeAccount = loadedAccounts[0];
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("
==================================================");
            Console.WriteLine($"Активный счет: {activeAccount.Title} ({activeAccount.Currency}) | Баланс: {activeAccount.Balance:N2}");
            Console.WriteLine($"Тип счета: {activeAccount.WithdrawalStrategy.StrategyName}");
            Console.WriteLine("==================================================");
            Console.WriteLine("1. Создать новый счет");
            Console.WriteLine("2. Выбрать активный счет");
            Console.WriteLine("3. Пополнить активный счет");
            Console.WriteLine("4. Списать средства (расход)");
            Console.WriteLine("5. Изменить стратегию списания на лету");
            Console.WriteLine("6. Выпустить банковскую карту к счету");
            Console.WriteLine("7. Аналитика расходов (LINQ)");
            Console.WriteLine("8. Общий капитал в RUB (Асинхронный курс ЦБ)");
            Console.WriteLine("0. Сохранить и выйти");
            Console.Write("
Выберите действие: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Название счета: ");
                        string title = Console.ReadLine()?.Trim() ?? "Новый счет";
                        if (accountMap.ContainsKey(title))
                        {
                            Console.WriteLine("Счет с таким названием уже существует.");
                            break;
                        }

                        Console.Write("Валюта (RUB, USD, EUR): ");
                        string currency = (Console.ReadLine()?.Trim().ToUpperInvariant()) switch
                        {
                            "USD" => "USD",
                            "EUR" => "EUR",
                            _ => "RUB"
                        };

                        Console.Write("Стартовый баланс: ");
                        decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal initBal);

                        Console.Write("Тип счета (1 - Дебетовый, 2 - Кредитный): ");
                        var strategy = AccountStrategyFactory.CreateStrategy(Console.ReadLine() ?? "1");

                        var newAcc = new Account(title, initBal, strategy) { Currency = currency };
                        newAcc.OnTransactionProcessed += SmsAlertService.CheckBalanceAlert;

                        accountRepo.Add(newAcc);
                        accountMap[newAcc.Title] = newAcc;
                        activeAccount = newAcc;
                        Console.WriteLine($"Счет '{newAcc.Title}' создан и выбран активным.");
                        break;

                    case "2":
                        Console.WriteLine("Доступные счета: " + string.Join(", ", accountMap.Keys));
                        Console.Write("Введите название счета: ");
                        string searchTitle = Console.ReadLine()?.Trim() ?? "";
                        if (accountMap.TryGetValue(searchTitle, out Account? found))
                        {
                            activeAccount = found;
                            Console.WriteLine($"Активный счет переключен на '{activeAccount.Title}'.");
                        }
                        else
                        {
                            Console.WriteLine("Счет не найден.");
                        }
                        break;

                    case "3":
                        Console.Write("Сумма пополнения: ");
                        if (decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal income) && income > 0)
                        {
                            activeAccount.Deposit(income);
                            allTransactions.Add(new Transaction(TransactionType.Income, income, "Пополнение", "Внесение средств"));
                            Console.WriteLine("Баланс успешно пополнен.");
                        }
                        break;

                    case "4":
                        Console.Write("Сумма расхода: ");
                        if (!decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal expense) || expense <= 0)
                        {
                            Console.WriteLine("Некорректная сумма.");
                            break;
                        }

                        Console.Write("Категория: ");
                        string category = Console.ReadLine() ?? "Разное";
                        Console.Write("Примечание: ");
                        string desc = Console.ReadLine() ?? "";

                        activeAccount.ProcessWithdrawal(expense, category, desc);
                        allTransactions.Add(new Transaction(TransactionType.Expense, expense, category, desc));
                        Console.WriteLine("Расход успешно зафиксирован.");
                        break;

                    case "5":
                        Console.Write("Новая стратегия (1 - Дебетовая, 2 - Кредитная): ");
                        var nextStrategy = AccountStrategyFactory.CreateStrategy(Console.ReadLine() ?? "");
                        activeAccount.ChangeStrategy(nextStrategy);
                        Console.WriteLine("Стратегия счета обновлена.");
                        break;

                    case "6":
                        Console.Write("Введите 16-значный номер карты: ");
                        string cardNum = Console.ReadLine() ?? "";
                        var cardDecorator = new BankCardDecorator(activeAccount, cardNum);
                        Console.WriteLine($"Карта успешно привязана! Номер: {cardDecorator.GetMaskedNumber()}");
                        break;

                    case "7":
                        var topCategories = analyticsService.GetTopExpenseCategories(allTransactions, 3);
                        decimal avgCheck = analyticsService.GetAverageExpense(allTransactions);

                        Console.WriteLine("
--- Топ-3 затратных категорий ---");
                        if (topCategories.Count == 0)
                            Console.WriteLine("Расходов пока нет.");
                        else
                            foreach (var kvp in topCategories)
                                Console.WriteLine($"{kvp.Key}: {kvp.Value:N2}");

                        Console.WriteLine($"Средний чек расходов: {avgCheck:N2}");
                        break;

                    case "8":
                        decimal totalInRub = 0m;
                        Console.WriteLine("
Запрос актуальных курсов ЦБ РФ...");

                        foreach (var acc in accountRepo.GetAll())
                        {
                            decimal rate;
                            try
                            {
                                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                                rate = await currencyService.GetRateToRubAsync(acc.Currency, cts.Token);
                            }
                            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
                            {
                                rate = acc.Currency switch { "USD" => 95m, "EUR" => 102m, _ => 1m };
                                Console.WriteLine($"[Сеть недоступна] Резервный курс для {acc.Currency}: {rate:N2} ₽");
                            }

                            decimal converted = acc.Balance * rate;
                            totalInRub += converted;
                            Console.WriteLine($"- {acc.Title}: {acc.Balance:N2} {acc.Currency} = {converted:N2} ₽");
                        }

                        Console.WriteLine($"ИТОГО КАПИТАЛ: {totalInRub:N2} ₽");
                        break;

                    case "0":
                        storageService.SaveWalletState(accountRepo.GetAll());
                        Console.WriteLine("Данные сохранены в wallet_database.json. До свидания!");
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }
            }
            catch (InsufficientFundsException ex)
            {
                Console.WriteLine($"[Отказ операции]: {ex.Message}");
                LogException("Списание средств", ex);
            }
            catch (InvalidCardNumberException ex)
            {
                Console.WriteLine($"[Ошибка карты]: {ex.Message}");
                LogException("Валидация карты", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Системная ошибка]: {ex.Message}");
                LogException("Общий сбой меню", ex);
            }
        }
    }

    private static void LogException(string context, Exception ex)
    {
        using var logger = new FileLogger();
        logger.LogError(context, ex);
    }
}
```

---

## Справочная информация: Подготовка рабочего места и Git

### 1. Установка среды разработки и .NET SDK
* **Visual Studio 2022 / 2026 Community** (Windows): установите с сайта Microsoft, отметив рабочую нагрузку **«Разработка классических приложений .NET»** (*.NET desktop development*).
* **JetBrains Rider или VS Code** (macOS / Linux / Windows): установите редактор и отдельно **.NET 8.0 SDK** (или новее).

### 2. Настройка Git и GitHub
Выполните в терминале первоначальную настройку:
```bash
git config --global user.name "Ivan Ivanov"
git config --global user.email "ivanov@example.com"
```

* **Публикация из Visual Studio**: меню **Git -> Создать репозиторий Git...**, выберите **GitHub**, укажите имя `FinTrack`, при необходимости включите **Private repository** и добавьте преподавателя `nikitaOsipof` в **Settings -> Collaborators** на сайте GitHub.
* **Сдача заданий**: после проверки каждого модуля откройте вкладку **Изменения Git (Git Changes)**, введите комментарий (например, `Модуль 5: добавлены стратегии и фабрика`) и нажмите **Зафиксировать все и отправить (Commit All and Push)**.
* **Добавление второго проекта (`Module01_Warmup`)**: в Обозревателе решений кликните правой кнопкой по строке **Решение «FinTrack» -> Добавить -> Создать проект... -> Консольное приложение (Console App)**. Для запуска нужного проекта выберите его правой кнопкой и нажмите **Назначить в качестве запускаемого проекта (Set as Startup Project)**.
