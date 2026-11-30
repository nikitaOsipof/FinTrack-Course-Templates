using System.Text.Json.Serialization;

namespace FinTrack.Models;

// Настройка полиморфного JSON для сохранения интерфейсов стратегий
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$strategyType")]
[JsonDerivedType(typeof(StandardDebitStrategy), typeDiscriminator: "debit")]
[JsonDerivedType(typeof(CreditWithLimitStrategy), typeDiscriminator: "credit")]
public interface IWithdrawalStrategy
{
    string StrategyName { get; }
    bool TryWithdraw(ref decimal balance, decimal amount);
}
