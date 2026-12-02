using HabitTracker.Core.Models;
using HabitTracker.Core.Statistics;
using Xunit;

namespace HabitTracker.Tests;

public class HabitStatisticsTests
{
    private static readonly DateTime Today = new(2027, 3, 10);

    [Fact]
    public void Empty_AllZero()
    {
        var s = HabitStatisticsCalculator.Calculate(Array.Empty<Habit>(), Today);
        Assert.Equal(0, s.TotalHabits);
        Assert.Equal(0, s.AverageProgressPercent);
        Assert.Empty(s.Rows);
    }

    [Fact]
    public void Mix_CountsAndRounding()
    {
        var habits = new[]
        {
            new Habit { Name="A", GoalDays=21, CurrentStreak=7, BestStreak=7, LastCompletedDate=Today },
            new Habit { Name="B", GoalDays=21, CurrentStreak=21, BestStreak=21, LastCompletedDate=Today },
            new Habit { Name="C", GoalDays=21, CurrentStreak=5, BestStreak=9, LastCompletedDate=Today.AddDays(-1) },
        };
        var s = HabitStatisticsCalculator.Calculate(habits, Today);
        Assert.Equal(3, s.TotalHabits);
        Assert.Equal(2, s.DoneToday);
        Assert.Equal(1, s.GoalsReached);
        Assert.Equal(21, s.LongestCurrentStreak);
        Assert.Equal(21, s.LongestEverStreak);
        Assert.Equal(52.4, s.AverageProgressPercent);
        Assert.Equal("B", s.Rows[0].Name);
    }
}