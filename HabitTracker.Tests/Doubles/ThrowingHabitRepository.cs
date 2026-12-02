using HabitTracker.Core.Abstractions;
using HabitTracker.Core.Models;

namespace HabitTracker.Tests.Doubles;

/// <summary>Двойник, имитирующий сбой хранилища (ТЗ 11.2, A18).</summary>
public sealed class ThrowingHabitRepository : IHabitRepository
{
    public Task<IReadOnlyList<Habit>> GetAllAsync() => throw new InvalidOperationException("storage down");
    public Task<Habit?> GetByIdAsync(int id) => throw new InvalidOperationException("storage down");
    public Task<int> InsertAsync(Habit habit) => throw new InvalidOperationException("storage down");
    public Task UpdateAsync(Habit habit) => throw new InvalidOperationException("storage down");
    public Task DeleteAsync(int id) => throw new InvalidOperationException("storage down");
}