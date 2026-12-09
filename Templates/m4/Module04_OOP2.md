# Техническое задание к Модулю 4.2: Объектное моделирование и иерархия домена

## Предметная область: Финтех / Проектирование тарификации счетов через наследование

### 💼 Бизнес-задача
Финтех-платформа расширяет линейку финансовых продуктов. Заказчику требуется поддержка двух типов счетов с разной логикой обработки остатка и издержек: дебетового (строгий зафиксированный запрет ухода в минус) и кредитного (лимит овердрафта 50 000 ₽ с удержанием комиссии 1% за обслуживание долга). 

Вам поручено спроектировать объектную модель домена, применив классическое наследование классов и полиморфизм на уровне переопределения методов.

---

### 🎯 Постановка задачи
В основном проекте приложения `FinTrack` полностью ликвидировать параллельные массивы. Спроектировать базовый класс `Account` и унаследовать от него два конкретных подкласса с разной логикой списания средств. В файле конфигурации проекта `.csproj` принудительно активировать компиляцию в режиме `<Nullable>enable</Nullable>`.

---

### 📋 Чек-лист требований к выполнению (Критерии приемки)
* [ ] **Активация Nullable:** В файле настроек `FinTrack.csproj` установить `<Nullable>enable</Nullable>`.
* [ ] **Базовый класс `Account`:** Разместить в папке `Models/`. Содержит автоматическое свойство `Title`, скрытый список транзакций `private readonly List<Transaction> _transactions` и защищенное свойство `public decimal Balance { get; protected set; }`. Метод списания должен быть объявлен как виртуальный: `public virtual bool Withdraw(decimal amount)`.
* [ ] **Подкласс `DebitAccount`:** Наследует от `Account`. Переопределяет (`override`) метод `Withdraw`: если `Balance - amount < 0`, транзакция отклоняется (возврат `false`), иначе баланс уменьшается, метод возвращает `true`.
* [ ] **Подкласс `CreditAccount`:** Наследует от `Account`. Переопределяет (`override`) метод `Withdraw`: разрешает уход в минус до `-50 000 ₽`. Если итоговый баланс становится отрицательным, рассчитывается и дополнительно списывается комиссия 1% от суммы `amount`. Если кредитный лимит превышен — возвращает `false`.

---

### 🛠️ Стартовый шаблон кода

#### 📄 Файл `Models/AccountB.cs` (Базовый класс)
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

#### 📄 Файл `Models/DebitAccount.cs` (Дебетовый подкласс)
```csharp
namespace FinTrack.Models;

public class DebitAccount : Account
{
    public DebitAccount(string title, decimal initialBalance) : base(title, initialBalance) { }

    public override bool Withdraw(decimal amount)
    {
        if (amount <= 0) return false;

        // TODO: Реализовать жесткую проверку: если баланса не хватает, вернуть false.
        // Иначе уменьшить Balance и вернуть true.
        return false;
    }
}
```

#### 📄 Файл `Models/CreditAccount.cs` (Кредитный подкласс)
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

        // TODO: Реализовать логику кредитного лимита и комиссии:
        // 1. Посчитать остаток: Balance - amount.
        // 2. Если остаток меньше нуля, рассчитать комиссию: amount * FeePercent.
        // 3. Проверить лимит: остаток - комиссия < -CreditLimit. Если превышен — вернуть false.
        // 4. Если лимит соблюден — обновить Balance на сумму списания и комиссии, вернуть true.
        return false;
    }
}
```
