using HabitTracker.Core.Catalogs;
using HabitTracker.Core.Models;
using HabitTracker.Core.Rules;

namespace HabitTracker.Core.Statistics;

/// <summary>Чистый расчёт сводной статистики (ТЗ 5.6, 7.4).</summary>
public static class HabitStatisticsCalculator
{
    public static HabitStatistics Calculate(IReadOnlyList<Habit> habits, DateTime today)
    {
        int total = habits.Count;
        int done = habits.Count(h => HabitRules.IsDoneToday(h, today));
        int reached = habits.Count(h => HabitRules.IsGoalReached(h, today));

        double avg = total > 0
            ? Math.Round(habits.Average(h => HabitRules.Progress(h, today) * 100), 1, MidpointRounding.AwayFromZero)
            : 0;

        int longestCurrent = total > 0 ? habits.Max(h => HabitRules.EffectiveStreak(h, today)) : 0;
        int longestEver = total > 0 ? habits.Max(h => h.BestStreak) : 0;

        var rows = habits
            .OrderByDescending(h => HabitRules.Progress(h, today))
            .ThenBy(h => h.Name, StringComparer.OrdinalIgnoreCase)
            .Select(h => new HabitProgressRow(
                h.Id, h.Name,
                HabitIcons.GetGlyph(h.IconKey), HabitColors.GetHex(h.ColorKey),
                HabitRules.EffectiveStreak(h, today), h.GoalDays,
                HabitRules.Progress(h, today),
                HabitRules.IsDoneToday(h, today), HabitRules.IsGoalReached(h, today)))
            .ToList();

        return new HabitStatistics(total, done, reached, avg, longestCurrent, longestEver, rows);
    }
}