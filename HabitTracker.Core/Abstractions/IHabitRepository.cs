using HabitTracker.Core.Models;

namespace HabitTracker.Core.Abstractions;

/// <summary>
/// Доступ к данным, только CRUD — без бизнес-правил (ТЗ 4.2).
/// Реализация на SQLite — в приложении; в тестах — InMemoryHabitRepository.
/// Технические исключения БД оборачиваются в HabitException(Storage) на границе слоя (ТЗ 10.1).
/// </summary>
public interface IHabitRepository
{
    Task<IReadOnlyList<Habit>> GetAllAsync();

    Task<Habit?> GetByIdAsync(int id);

    /// <summary>Сохраняет новую привычку и возвращает присвоенный Id.</summary>
    Task<int> InsertAsync(Habit habit);

    Task UpdateAsync(Habit habit);

    Task DeleteAsync(int id);
}