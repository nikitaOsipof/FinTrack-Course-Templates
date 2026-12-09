// Файл: Models/AccountB.cs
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