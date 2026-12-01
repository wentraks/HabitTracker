using HabitTracker.Core.Models;

namespace HabitTracker.Core.Abstractions;

/// <summary>
/// Бизнес-слой приложения (ТЗ 4.3): правила серии, валидация, лимиты, статистика.
/// Все ожидаемые ошибки — HabitException с Kind; ViewModel ловит их и показывает уведомления.
/// </summary>
public interface IHabitService
{
    /// <summary>Все привычки. При сбое хранилища — HabitException(Storage).</summary>
    Task<IReadOnlyList<Habit>> GetAllAsync();

    /// <summary>Создание привычки. Ошибки: ValidationFailed, DuplicateName, LimitReached, Storage.</summary>
    Task<Habit> AddAsync(NewHabit request);

    /// <summary>Отметка «выполнено сегодня» (правила R1–R7). Ошибки: NotFound, ClockMovedBack, Storage.</summary>
    Task<MarkResult> MarkCompletedTodayAsync(int habitId);

    /// <summary>Удаление. Ошибки: NotFound, Storage.</summary>
    Task DeleteAsync(int habitId);

    /// <summary>Сводная статистика. При сбое хранилища — HabitException(Storage).</summary>
    Task<HabitStatistics> GetStatisticsAsync();
}