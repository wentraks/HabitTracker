using HabitTracker.Core.Catalogs;
using SQLite;

namespace HabitTracker.Core.Models;

/// <summary>
/// Привычка. Хранится в SQLite (таблица Habits).
/// Только данные: «выполнена ли сегодня», прогресс и т.п. вычисляются
/// в Core по текущей дате через IClock и не хранятся (ТЗ 5.1).
/// </summary>
[Table("Habits")]
public class Habit
{
    
    /// <summary>Первичный ключ, автоинкремент.</summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>Название: обязательно, 3–50 символов после обрезки пробелов, уникально без учёта регистра.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Описание: необязательно, не более 200 символов.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Ключ иконки из справочника HabitIcons (в БД — ключ, не эмодзи).</summary>
    public string IconKey { get; set; } = HabitIcons.Default;

    /// <summary>Ключ цвета из справочника HabitColors (в БД — ключ, не HEX).</summary>
    public string ColorKey { get; set; } = HabitColors.Default;

    /// <summary>Цель, дней подряд. Допустимые значения: 7, 14, 21, 30, 66, 100.</summary>
    public int GoalDays { get; set; } = 21;

    /// <summary>Сохранённая серия. При пропуске дня в БД НЕ обнуляется (ТЗ 6.2).</summary>
    public int CurrentStreak { get; set; }

    /// <summary>Лучшая серия за всё время, всегда ≥ CurrentStreak.</summary>
    public int BestStreak { get; set; }

    /// <summary>Дата последней отметки без времени; null — ни разу не отмечена.</summary>
    public DateTime? LastCompletedDate { get; set; }

    /// <summary>Дата создания. Устанавливает сервис по IClock, а не DateTime.Now.</summary>
    public DateTime CreatedAt { get; set; }
}