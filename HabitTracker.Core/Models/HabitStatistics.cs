namespace HabitTracker.Core.Models;

/// <summary>Сводная статистика по всем привычкам (ТЗ 5.6).</summary>
/// <param name="TotalHabits">Всего привычек.</param>
/// <param name="DoneToday">Отмечено сегодня.</param>
/// <param name="GoalsReached">Привычек с достигнутой целью.</param>
/// <param name="AverageProgressPercent">Средний прогресс, 0..100, округление до 1 знака.</param>
/// <param name="LongestCurrentStreak">Максимальная ЭФФЕКТИВНАЯ серия на сегодня.</param>
/// <param name="LongestEverStreak">Максимальный BestStreak за всё время.</param>
/// <param name="Rows">Строки списка «Все привычки».</param>
public sealed record HabitStatistics(
    int TotalHabits,
    int DoneToday,
    int GoalsReached,
    double AverageProgressPercent,
    int LongestCurrentStreak,
    int LongestEverStreak,
    IReadOnlyList<HabitProgressRow> Rows);

/// <summary>Строка привычки в списке статистики (ТЗ 5.6).</summary>
public sealed record HabitProgressRow(
    int Id,
    string Name,
    string Glyph,
    string ColorHex,
    int EffectiveStreak,
    int GoalDays,
    double Progress,
    bool IsDoneToday,
    bool IsGoalReached);