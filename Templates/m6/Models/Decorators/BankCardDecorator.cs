using System;

namespace FinTrack.Models.Decorators;

public class BankCardDecorator : AccountDecorator
{
    public string CardNumber { get; }

    public BankCardDecorator(Account baseAccount, string cardNumber) : base(baseAccount)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            throw new ArgumentException("Номер карты не может быть пустым.");

        // TODO: Вызвать вашу реализацию алгоритма Луна из Занятия 3.
        // Если номер прошел проверку — очистить его от пробелов и сохранить в CardNumber.
        // Если не прошел — временно записать строку "INVALID-CARD"
        CardNumber = cardNumber.Replace(" ", "");
    }

    public string GetMaskedNumber()
    {
        // TODO: Используя синтаксис срезов (Index/Range) или подстроки, 
        // маскировать номер, оставив видимыми только последние 4 цифры.
        return CardNumber;
    }
}
