namespace HabitTracker.Core.Models;

/// <summary>Исход отметки «выполнено сегодня» (ТЗ 5.4).</summary>
public enum MarkOutcome
{
    /// <summary>Серия увеличена.</summary>
    Completed,

    /// <summary>Серия увеличена и ВПЕРВЫЕ достигла цели (ровно в день равенства, ТЗ R7).</summary>
    GoalReached,

    /// <summary>Сегодня уже отмечено, ничего не изменилось. Это не ошибка (ТЗ R2).</summary>
    AlreadyDoneToday
}

/// <summary>Результат отметки: исход и обновлённая привычка.</summary>
public sealed record MarkResult(MarkOutcome Outcome, Habit Habit);