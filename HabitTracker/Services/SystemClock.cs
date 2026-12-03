using HabitTracker.Core.Abstractions;

namespace HabitTracker.Services;

/// <summary>Реальное время устройства: локальная дата без времени (ТЗ 4.3).</summary>
public sealed class SystemClock : IClock
{
    public DateTime Today => DateTime.Today;
}