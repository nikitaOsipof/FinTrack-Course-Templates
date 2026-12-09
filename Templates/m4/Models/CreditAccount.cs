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
