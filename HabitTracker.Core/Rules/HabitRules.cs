using HabitTracker.Core.Errors;
using HabitTracker.Core.Models;

namespace HabitTracker.Core.Rules;

/// <summary>
/// Чистые бизнес-правила серии и прогресса (ТЗ 6.1–6.3).
/// Не зависят от MAUI и БД; дата передаётся явно (из IClock).
/// </summary>
public static class HabitRules
{
    /// <summary>
    /// Отметка «выполнено сегодня» (правила R1–R7).
    /// Мутирует переданную привычку; при R5 бросает исключение ДО любых изменений.
    /// </summary>
    public static MarkOutcome ApplyMark(Habit habit, DateTime today)
    {
        today = today.Date;
        DateTime? last = habit.LastCompletedDate?.Date;

        // R5: дата устройства раньше последней отметки — данные не меняем.
        if (last > today)
            throw new HabitException(HabitErrorKind.ClockMovedBack,
                "Дата устройства раньше даты последней отметки.");

        // R2: сегодня уже отмечено — ничего не меняем, не ошибка.
        if (last == today)
            return MarkOutcome.AlreadyDoneToday;

        // R3: вчера — продолжаем серию; R1 (null) и R4 (пропуск) — начинаем заново.
        if (last == today.AddDays(-1))
            habit.CurrentStreak += 1;
        else
            habit.CurrentStreak = 1;

        habit.LastCompletedDate = today;

        // R6: обновляем рекорд.
        if (habit.CurrentStreak > habit.BestStreak)
            habit.BestStreak = habit.CurrentStreak;

        // R7: ровно в день равенства цели — GoalReached, иначе Completed.
        return habit.CurrentStreak == habit.GoalDays
            ? MarkOutcome.GoalReached
            : MarkOutcome.Completed;
    }

    /// <summary>Эффективная серия на сегодня (ТЗ 6.2).</summary>
    public static int EffectiveStreak(Habit habit, DateTime today)
    {
        today = today.Date;
        DateTime? last = habit.LastCompletedDate?.Date;

        if (last is null) return 0;
        if (last > today) return habit.CurrentStreak; // некорректная дата устройства
        if (last == today || last == today.AddDays(-1)) return habit.CurrentStreak;
        return 0; // серия прервана
    }

    /// <summary>Серия была, но прервана (ТЗ 6.2).</summary>
    public static bool IsStreakBroken(Habit habit, DateTime today)
    {
        DateTime? last = habit.LastCompletedDate?.Date;
        return last is not null && last < today.Date.AddDays(-1);
    }

    /// <summary>Отмечена ли сегодня (ТЗ 5.5).</summary>
    public static bool IsDoneToday(Habit habit, DateTime today)
        => habit.LastCompletedDate?.Date == today.Date;

    /// <summary>Цель достигнута (ТЗ 6.3).</summary>
    public static bool IsGoalReached(Habit habit, DateTime today)
        => EffectiveStreak(habit, today) >= habit.GoalDays;

    /// <summary>Прогресс 0.0…1.0 для ProgressBar (ТЗ 6.3).</summary>
    public static double Progress(Habit habit, DateTime today)
    {
        if (habit.GoalDays <= 0) return 0; // защита от повреждённых данных
        double value = (double)EffectiveStreak(habit, today) / habit.GoalDays;
        return Math.Min(value, 1.0);
    }

    /// <summary>Проценты для текста, округление до целого (ТЗ 6.3).</summary>
    public static int Percent(Habit habit, DateTime today)
        => (int)Math.Round(Progress(habit, today) * 100, MidpointRounding.AwayFromZero);
}