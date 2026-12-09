# Техническое задание к Модулю 4.1: Объектное моделирование и инкапсуляция домена

## Предметная область: Финтех / Надежность хранения данных и инкапсуляция бизнес-логики

### 💼 Бизнес-задача
Текущая версия прототипа на базе процедурного кода и параллельных массивов исчерпала запас масштабируемости. При добавлении новых финансовых атрибутов (уникальных ID, системных дат) архитектура теряет стабильность, а риски рассинхронизации индексов в массивах угрожают целостности баланса. 

Заказчик требует провести полный рефакторинг ядра системы и перевести его на объектно-ориентированные рельсы (ООП) для жесткой защиты бизнес-логики. Дополнительное требование — активировать в компиляторе режим строгой проверки указателей на пустые значения (`Nullable`), чтобы полностью исключить скрытые сбои (ошибки `NullReferenceException`) при обработке пустых строк.

---

### 🎯 Постановка задачи
В основном проекте приложения `FinTrack` полностью ликвидировать параллельные массивы. Спроектировать и распределить по архитектурным папкам строго инкапсулированные классы предметной области (домена). В файле конфигурации проекта `.csproj` принудительно активировать компиляцию в режиме `<Nullable>enable</Nullable>` и устранить все предупреждения.

---

### 📋 Чек-лист требований к выполнению (Критерии приемки)
* [ ] **Активация Nullable:** В файле настроек `FinTrack.csproj` заменить строку `<Nullable>disable</Nullable>` на `<Nullable>enable</Nullable>`. Код должен быть переписан так, чтобы компилятор не выдавал ни одного предупреждения.
* [ ] **Тип данных `TransactionType` (enum):** Разместить в папке `Models/`. Перечисление должно содержать два значения: `Income` (Доход/Начисление) и `Expense` (Расход/Списание).
* [ ] **Модель данных `Transaction` (record):** Разместить в папке `Models/`. Оформить в виде современной неизменяемой записи (`public record`), содержащей свойства: `Id` (Guid, генерируется автоматически), `Date` (DateTime, проставляется текущим временем), `Type` (`TransactionType`), `Category` и `Description`. 
* [ ] **Доменная валидация:** Внедрить в свойство `Amount` (Сумма) класса или записи транзакции проверку: если передается число меньше или равное нулю, система должна выбрасывать контролируемую ошибку `ArgumentException` с понятным текстом.
* [ ] **Сущность `Account` (class):** Разместить в папке `Models/`. Класс должен инкапсулировать состояние счета:
  * Текстовое название счета `Title`.
  * Свойство текущего остатка `Balance`, защищенное от прямого изменения извне с помощью закрытого сеттера (`public decimal Balance { get; private set; }`).
  * Скрытую внутреннюю коллекцию `private readonly List<Transaction> _transactions`.
* [ ] **Изоляция изменений:** Внедрить метод `AddTransaction(Transaction transaction)`. Изменение баланса (`Balance`) должно происходить строго внутри этого метода на основе типа переданной транзакции. Прямой доступ к списку транзакций извне должен быть закрыт — для просмотра истории реализовать метод `GetHistory()`, возвращающий коллекцию только для чтения (`AsReadOnly()`).

---

### 🛠️ Стартовый шаблон кода

#### 📄 Файл `Models/Transaction.cs`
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
            // TODO: Реализовать доменную валидацию: если значение <= 0, выбрасывать ArgumentException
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

#### 📄 Файл `Models/Account.cs`
```csharp
using System;
using System.Collections.Generic;

namespace FinTrack.Models;

public class Account
{
    // Полное скрытие внутренней коллекции
    private readonly List<Transaction> _transactions = new();

    public string Title { get; set; }
    
    // Инкапсуляция: изменять баланс может только внутренний код класса Account
    public decimal Balance { get; private set; }

    public Account(string title, decimal initialBalance)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Основной счет" : title;
        Balance = initialBalance;
    }

    public void AddTransaction(Transaction transaction)
    {
        if (transaction == null) return;

        // TODO: 1. Добавить входящий объект транзакции во внутренний список _transactions.
        // TODO: 2. На основе типа транзакции (Income/Expense) выполнить математический пересчет Balance счета.
    }

    // Экспорт коллекции в режиме "только для чтения"
    public IReadOnlyList<Transaction> GetHistory() => _transactions.AsReadOnly();
}
```
