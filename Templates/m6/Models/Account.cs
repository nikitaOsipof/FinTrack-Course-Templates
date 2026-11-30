// Файл: Models/Account.cs
using System;
using FinTrack.Storage;

namespace FinTrack.Models;

public class Account : IEntity
{
    public Guid Id { get; init; } = Guid.NewGuid(); // Реализация интерфейса IEntity
    public string Title { get; set; }
    public decimal Balance { get; private set; }
    public IWithdrawalStrategy WithdrawalStrategy { get; private set; }

    public Account(string title, decimal initialBalance, IWithdrawalStrategy strategy)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Новый счет" : title;
        Balance = initialBalance;
        WithdrawalStrategy = strategy;
    }

    public bool Withdraw(decimal amount)
    {
        decimal tempBalance = Balance;
        if (WithdrawalStrategy.TryWithdraw(ref tempBalance, amount))
        {
            Balance = tempBalance;
            return true;
        }
        return false;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0) Balance += amount;
    }
}
