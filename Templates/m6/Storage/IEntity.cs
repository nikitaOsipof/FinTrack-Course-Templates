// Файл: Storage/IEntity.cs
using System;

namespace FinTrack.Storage;

public interface IEntity
{
    Guid Id { get; }
}
