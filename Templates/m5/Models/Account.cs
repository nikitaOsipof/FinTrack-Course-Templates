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
        // TODO: Проверить, что сумма amount > 0.
        // TODO: Создать временную переменную tempBalance и скопировать туда текущий Balance.
        // TODO: Передать tempBalance по ссылке (ref) в метод TryWithdraw текущей стратегии.
        // TODO: Если стратегия вернула true — зафиксировать изменения (Balance = tempBalance) и вернуть true.
        return false;
    }
}
