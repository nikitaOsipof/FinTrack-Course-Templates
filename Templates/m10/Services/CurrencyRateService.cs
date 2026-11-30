using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FinTrack.Services;

public class CurrencyRateService
{
    private readonly HttpClient _httpClient;
    private const string DailyCbrUrl = "https://cbr-xml-daily.ru";

    public CurrencyRateService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    /// <summary>
    /// Асинхронно запрашивает курс переданной валюты к рублю с серверов ЦБ РФ
    /// </summary>
    public async Task<decimal> GetRateToRubAsync(string currencyCode, CancellationToken cancellationToken = default)
    {
        // TODO: Если передан код "RUB" — немедленно вернуть 1.0m.
        // TODO: Выполнить асинхронный GET-запрос через _httpClient.GetAsync с поддержкой токена отмены.
        // TODO: Вызвать EnsureSuccessStatusCode для проверки успешности ответа сервера.
        // TODO: Асинхронно прочитать тело ответа как строку (ReadAsStringAsync).
        
		// Реализовано: Распарсить строку через JsonDocument.Parse и извлечь узел ["Valute"][currencyCode]["Value"].
        decimal rate = targetCurrencyNode.GetProperty("Value").GetDecimal();
        return rate;
    }
}
