namespace HabitTracker.Core.Abstractions;

/// <summary>
/// Источник «сегодня» (ТЗ 4.3). Единственное место, где Core узнаёт дату.
/// В приложении — SystemClock, в тестах — FakeClock с изменяемой датой.
/// </summary>
public interface IClock
{
    /// <summary>Локальная дата без времени (время 00:00).</summary>
    DateTime Today { get; }
}