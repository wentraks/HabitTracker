namespace HabitTracker.Core.Models;

/// <summary>
/// Запрос на создание привычки (ТЗ 5.3).
/// Иммутабельный record: сервис валидирует запрос и сам создаёт Habit.
/// </summary>
public sealed record NewHabit(
    string Name,
    string Description,
    string IconKey,
    string ColorKey,
    int GoalDays);