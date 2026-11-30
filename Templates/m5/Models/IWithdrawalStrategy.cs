namespace FinTrack.Models;

public interface IWithdrawalStrategy
{
    string StrategyName { get; }
    
    // Передача баланса по ссылке (ref) для проведения расчетов "на месте"
    bool TryWithdraw(ref decimal balance, decimal amount);
}

public class StandardDebitStrategy : IWithdrawalStrategy
{
    public string StrategyName => "Дебетовый счет (без овердрафта)";

    public bool TryWithdraw(ref decimal balance, decimal amount)
    {
        // TODO: Реализовать логику дебетового счета.
        // Проверить, достаточно ли средств (balance - amount >= 0).
        // Если да — уменьшить баланс на сумму операции и вернуть true. Иначе — false.
        return false;
    }
}

public class CreditWithLimitStrategy : IWithdrawalStrategy
{
    public string StrategyName => "Кредитный счет (Лимит 50 000 ₽, Комиссия 1%)";

    public bool TryWithdraw(ref decimal balance, decimal amount)
    {
        // TODO: Реализовать сложную финтех-логику кредитного счета.
        // 1. Посчитать баланс после списания (balance - amount).
        // 2. Если итоговый баланс уходит в минус — рассчитать комиссию 1% от суммы операции и вычесть её тоже.
        // 3. Проверить, не превысил ли новый остаток жесткий лимит в -50 000 ₽.
        // 4. Если лимит не превышен — обновить переменную balance и вернуть true, иначе — false.
        return false;
    }
}
