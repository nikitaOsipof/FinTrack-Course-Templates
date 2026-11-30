// Файл: Storage/InMemoryRepository.cs
using System;
using System.Collections.Generic;

namespace FinTrack.Storage;

public interface IRepository<T> where T : IEntity
{
    void Add(T item);
    T? GetById(Guid id);
    IReadOnlyList<T> GetAll();
    bool Remove(Guid id);
}

public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> _items = new();

    public void Add(T item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));

        // TODO: Проверить с помощью метода Exists или Any, нет ли в списке _items элемента с таким же Id.
        // Если есть — выдать ArgumentException. Если нет — добавить через _items.Add(item);
    }

    public T? GetById(Guid id)
    {
        // TODO: Найти и вернуть элемент по Id (используя Find или FirstOrDefault)
        return default;
    }

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    public bool Remove(Guid id)
    {
        // TODO: Найти элемент по Id и удалить его из списка _items. Вернуть true, если удаление успешно.
        return false;
    }
}
