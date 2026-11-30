using System;
using FinTrack.Events;
using FinTrack.Diagnostics;

namespace FinTrack.Models;

public class Account : FinTrack.Storage.IEntity
{
    // ... существующие свойства (Title, Balance, Strategy) ...

    // TODO: Объявить событие OnTransactionProcessed на основе стандартного EventHandler<TransactionEventArgs>
    

    public void ProcessWithdrawal(decimal amount, string category, string description)
    {
        decimal tempBalance = Balance;
        
               
		// TODO: Выполнить списание через стратегию. Если сбой — выкинуть InsufficientFundsException (из Модуля 7).
        // TODO: Если успешно — вызвать событие OnTransactionProcessed, передав аргументы транзакции.
        return false;
    }
}
