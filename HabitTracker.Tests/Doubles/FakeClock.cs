using HabitTracker.Core.Abstractions;

namespace HabitTracker.Tests.Doubles;

/// <summary>Тестовый двойник IClock с изменяемой датой (ТЗ 11.2).</summary>
public sealed class FakeClock : IClock
{
    private DateTime _today;
    public FakeClock(DateTime today) => _today = today.Date;
    public DateTime Today => _today;
    public void SetToday(DateTime today) => _today = today.Date;
}