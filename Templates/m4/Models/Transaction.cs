// Файл: Models/Transaction.cs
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
            // Бизнес-валидация домена
            if (value <= 0) 
                throw new ArgumentException("Сумма транзакции должна быть строго больше нуля.");
            _amount = value;
        }
    }

    public Transaction(TransactionType type, decimal amount, string category, string description)
    {
        Type = type;
        Amount = amount; // Вызов валидации в свойствах
        Category = string.IsNullOrWhiteSpace(category) ? "Разное" : category;
        Description = description;
    }
}
