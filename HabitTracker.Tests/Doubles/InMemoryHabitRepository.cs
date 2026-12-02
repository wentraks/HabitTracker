using HabitTracker.Core.Abstractions;
using HabitTracker.Core.Models;

namespace HabitTracker.Tests.Doubles;

/// <summary>Репозиторий в памяти (ТЗ 11.2). Хранит копии, как реальная БД.</summary>
public sealed class InMemoryHabitRepository : IHabitRepository
{
    private readonly List<Habit> _items = new();
    private int _nextId = 1;

    public Task<IReadOnlyList<Habit>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<Habit>>(_items.Select(Clone).ToList());

    public Task<Habit?> GetByIdAsync(int id)
    {
        var found = _items.FirstOrDefault(h => h.Id == id);
        return Task.FromResult<Habit?>(found is null ? null : Clone(found));
    }

    public Task<int> InsertAsync(Habit habit)
    {
        var copy = Clone(habit);
        copy.Id = _nextId++;
        _items.Add(copy);
        return Task.FromResult(copy.Id);
    }

    public Task UpdateAsync(Habit habit)
    {
        int i = _items.FindIndex(h => h.Id == habit.Id);
        if (i >= 0) _items[i] = Clone(habit);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _items.RemoveAll(h => h.Id == id);
        return Task.CompletedTask;
    }

    public void Seed(Habit habit)
    {
        var copy = Clone(habit);
        if (copy.Id == 0) copy.Id = _nextId++;
        _items.Add(copy);
    }

    private static Habit Clone(Habit h) => new()
    {
        Id = h.Id, Name = h.Name, Description = h.Description,
        IconKey = h.IconKey, ColorKey = h.ColorKey, GoalDays = h.GoalDays,
        CurrentStreak = h.CurrentStreak, BestStreak = h.BestStreak,
        LastCompletedDate = h.LastCompletedDate, CreatedAt = h.CreatedAt,
    };
}