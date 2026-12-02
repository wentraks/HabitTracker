using HabitTracker.Core.Models;
using HabitTracker.Core.Rules;

namespace HabitTracker.Core.Sorting;

/// <summary>Чистая сортировка списка главной страницы (ТЗ 7.3).</summary>
public static class HabitSorting
{
    /// <summary>
    /// Невыполненные сегодня — сначала (по убыванию эффективной серии,
    /// затем по названию без учёта регистра); выполненные — в конце.
    /// </summary>
    public static IReadOnlyList<Habit> SortForMainList(IReadOnlyList<Habit> habits, DateTime today)
        => habits
            .OrderBy(h => HabitRules.IsDoneToday(h, today))
            .ThenByDescending(h => HabitRules.EffectiveStreak(h, today))
            .ThenBy(h => h.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
}