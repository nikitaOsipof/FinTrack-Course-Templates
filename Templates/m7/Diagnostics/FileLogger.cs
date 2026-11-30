using System;
using System.IO;

namespace FinTrack.Diagnostics;

public class FileLogger : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    public FileLogger(string filePath = "fintrack_errors.log")
    {
        // Открыть текстовый файл в режиме дозаписи (append: true)
        
    }

    public void LogError(string operationContext, Exception ex)
    {
        // TODO: Проверить флаг _disposed. Если true — выйти
        // TODO: Записать в файл системную дату, контекст сбоя, имя исключения и сообщение (Message)
        
    }

    public void Dispose()
    {
        // TODO: Реализовать паттерн Dispose: проверить флаг _disposed.
        // TODO: Освободить ресурсы _writer (вызвать его Dispose) и установить флаг в true;
    }
}
