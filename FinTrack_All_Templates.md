# Каталог шаблонов кода `Templates` (Модули 1–10)

Каждый раздел ниже соответствует отдельному файлу внутри папки `Templates/m1` ... `Templates/m10`.

## `Templates/m1/ex01.cs`

```csharp
using System;
using System.Globalization;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "FinTrack MVP v0.1 — Расчетное ядро";

        Console.WriteLine("=== Финансовое ядро FinTrack MVP ===\n");

        Console.Write("Введите стартовый остаток по счету (руб.): ");
        string balanceInput = Console.ReadLine();

        // Задание: заменить Parse на безопасный decimal.TryParse с проверкой на отрицательное число
        decimal currentBalance = decimal.Parse(balanceInput, CultureInfo.InvariantCulture);

        Console.WriteLine($"Текущий баланс инициализирован: {currentBalance:N2} ₽\n");

        // TODO: 1. Запросить параметры транзакции: тип (1 - Начисление, 2 - Списание), сумму, категорию и примечание.
        // TODO: 2. Выполнить валидацию ввода (сумма должна быть строго больше нуля).
        // TODO: 3. Пересчитать остаток на счете и вывести официальный финансовый чек на экран.

        Console.WriteLine("\nДля завершения работы MVP нажмите Enter...");
        Console.ReadLine();
    }
}
```

## `Templates/m2/ex02.cs`

```csharp
using System;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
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
```

## `Templates/m3/ex03.cs`

```csharp
using System;

namespace CardValidatorWarmup;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string[] testCards = {
            "2200 7001 2345 6781",
            "4111 1111 1111 1111",
            "4111 1111 1111 1112",
            "4111 1111 111A 1111"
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

## `Templates/m4/Models/Transaction.cs`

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

## `Templates/m4/Models/Account.cs`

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

## `Templates/m4/Models/AccountB.cs`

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

## `Templates/m4/Models/DebitAccount.cs`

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

## `Templates/m4/Models/CreditAccount.cs`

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

## `Templates/m5/Models/IWithdrawalStrategy.cs`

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

## `Templates/m5/Models/Account.cs`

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

## `Templates/m5/Factories/AccountStrategyFactory.cs`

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

## `Templates/m6/Storage/IEntity.cs`

```csharp
using System;

namespace FinTrack.Storage;

public interface IEntity
{
    Guid Id { get; }
}
```

## `Templates/m6/Storage/InMemoryRepository.cs`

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

## `Templates/m6/Models/Decorators/AccountDecorator.cs`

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

## `Templates/m6/Models/Decorators/BankCardDecorator.cs`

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

## `Templates/m7/Diagnostics/Exceptions.cs`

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

## `Templates/m7/Diagnostics/FileLogger.cs`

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

## `Templates/m8/Events/TransactionEventArgs.cs`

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

## `Templates/m8/Services/SmsAlertService.cs`

```csharp
using System;
using FinTrack.Events;
using FinTrack.Models;

namespace FinTrack.Services;

public static class SmsAlertService
{
    public static void CheckBalanceAlert(object? sender, TransactionEventArgs e)
    {
        // TODO: Если sender является Account и Balance < 1000m, вывести предупреждение красным цветом
    }
}
```

## `Templates/m8/Services/AnalyticsService.cs`

```csharp
using System.Collections.Generic;
using System.Linq;
using FinTrack.Models;

namespace FinTrack.Services;

public class AnalyticsService
{
    public Dictionary<string, decimal> GetTopExpenseCategories(IEnumerable<Transaction> transactions, int topCount = 3)
    {
        // TODO: Реализовать LINQ-цепочку: Where -> GroupBy -> OrderByDescending -> Take -> ToDictionary
        throw new System.NotImplementedException();
    }

    public decimal GetAverageExpense(IEnumerable<Transaction> transactions)
    {
        // TODO: Вернуть средний чек расходов через LINQ Average с проверкой на пустоту выборки
        throw new System.NotImplementedException();
    }
}
```

## `Templates/m9/Models/IWithdrawalStrategy.cs`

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

## `Templates/m9/Services/JsonStorageService.cs`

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

## `Templates/m10/Models/Account.cs`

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

## `Templates/m10/Services/CurrencyRateService.cs`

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
