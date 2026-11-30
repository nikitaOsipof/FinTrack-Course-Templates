using System.Collections.Generic;
using System.Linq;
using FinTrack.Models;

namespace FinTrack.Services;

public class AnalyticsService
{
    public Dictionary<string, decimal> GetTopExpenseCategories(IEnumerable<Transaction> transactions, int topCount = 3)
    {
        // TODO: Написать LINQ-цепочку: Where (фильтр расходов) -> GroupBy (по категориям) 
        // -> OrderByDescending (по сумме группы) -> Take (ограничение количества) -> ToDictionary.
        return null!;
    }

    public decimal GetAverageExpense(IEnumerable<Transaction> transactions)
    {
        // TODO: Вернуть средний чек расходов через LINQ-метод Average (проверить на пустоту выборки!)
        
        return expenses.Any() ? expenses.Average(t => t.Amount) : 0m;
    }
}
