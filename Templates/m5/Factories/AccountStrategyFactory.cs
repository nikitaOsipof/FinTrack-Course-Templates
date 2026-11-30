using System;
using FinTrack.Models;

namespace FinTrack.Factories;

public static class AccountStrategyFactory
{
    public static IWithdrawalStrategy CreateStrategy(string choice)
    {
        // TODO: Реализовать switch-выражение.
        // "1" -> вернуть новый StandardDebitStrategy
        // "2" -> вернуть новый CreditWithLimitStrategy
        // Любой другой ввод -> выбросить ArgumentException
        throw new NotImplementedException();
    }
}
