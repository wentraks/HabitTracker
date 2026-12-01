namespace HabitTracker.Core.Errors;

/// <summary>Вид ожидаемой бизнес-ошибки (ТЗ 5.4). ViewModel превращает Kind в уведомление N01–N16.</summary>
public enum HabitErrorKind
{
    /// <summary>Нарушены правила ввода.</summary>
    ValidationFailed,

    /// <summary>Привычка с таким названием уже есть.</summary>
    DuplicateName,

    /// <summary>Достигнут предел количества привычек (30).</summary>
    LimitReached,

    /// <summary>Привычка не найдена (например, удалена).</summary>
    NotFound,

    /// <summary>Дата устройства раньше даты последней отметки.</summary>
    ClockMovedBack,

    /// <summary>Сбой хранилища (обёртка над исключениями БД).</summary>
    Storage
}

/// <summary>
/// Типизированная бизнес-ошибка (ТЗ 5.4, 10.1).
/// Message — для журнала, НЕ для показа пользователю.
/// </summary>
public class HabitException : Exception
{
    /// <summary>Вид ошибки — по нему ViewModel выбирает канал и текст уведомления.</summary>
    public HabitErrorKind Kind { get; }

    /// <summary>Для ValidationFailed: имя поля → сообщение (ТЗ 9.3). Для прочих видов — пустой словарь.</summary>
    public IReadOnlyDictionary<string, string> FieldErrors { get; }

    public HabitException(
        HabitErrorKind kind,
        string message,
        IReadOnlyDictionary<string, string>? fieldErrors = null,
        Exception? inner = null)
        : base(message, inner)
    {
        Kind = kind;
        FieldErrors = fieldErrors ?? new Dictionary<string, string>();
    }
}