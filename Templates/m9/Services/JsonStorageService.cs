using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using FinTrack.Models;

namespace FinTrack.Services;

public class JsonStorageService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public JsonStorageService(string filePath = "wallet_database.json")
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions { WriteIndented = true }; // Читаемый JSON
    }

    public void SaveWalletState(IEnumerable<Account> accounts)
    {
        // TODO: Настроить JsonSerializerOptions (включить WriteIndented для красивых отступов).
        // TODO: Сериализовать коллекцию счетов в JSON-строку.
        // TODO: Записать строку в файл через File.WriteAllText.
    }

    public List<Account> LoadWalletState()
    {
        // TODO: Проверить, существует ли файл (File.Exists). Если нет — вернуть пустой List<Account>.
        // TODO: Считать JSON-строку из файла.
        // TODO: Десериализовать строку в List<Account> и вернуть его. Защитить от возврата null.
    }
}
