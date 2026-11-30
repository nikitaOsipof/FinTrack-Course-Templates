// Файл: Models/Account.cs
using System;
using System.Collections.Generic;

namespace FinTrack.Models;

public class Account
{
    // Полное скрытие внутренней коллекции от внешнего изменения
    private readonly List<Transaction> _transactions = new();

    public string Title { get; set; }
    
    // Баланс защищен инкапсуляцией — извне его изменить нельзя, только прочитать
    public decimal Balance { get; private set; } [4.4]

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

    // Безопасный возврат коллекции только для чтения
    public IReadOnlyList<Transaction> GetHistory() => _transactions.AsReadOnly();
}
