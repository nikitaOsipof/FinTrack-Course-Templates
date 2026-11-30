// Файл: Models/Decorators/AccountDecorator.cs
namespace FinTrack.Models.Decorators;

using FinTrack.Models;

public abstract class AccountDecorator : Account
{
    protected readonly Account BaseAccount;

    protected AccountDecorator(Account baseAccount) 
        : base(baseAccount.Title, baseAccount.Balance, baseAccount.WithdrawalStrategy)
    {
        BaseAccount = baseAccount;
    }
}
