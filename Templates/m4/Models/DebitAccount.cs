using System;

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
