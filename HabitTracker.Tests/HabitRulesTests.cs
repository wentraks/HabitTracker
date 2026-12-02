using System.Globalization;
using HabitTracker.Core.Errors;
using HabitTracker.Core.Models;
using HabitTracker.Core.Rules;
using HabitTracker.Tests.Doubles;
using Xunit;

namespace HabitTracker.Tests;

public class HabitRulesTests
{
    private static DateTime D(string s) => DateTime.Parse(s, CultureInfo.InvariantCulture);

    private static Habit Make(string? last, int goal, int cur, int best) => new()
    {
        GoalDays = goal,
        CurrentStreak = cur,
        BestStreak = best,
        LastCompletedDate = last is null ? null : D(last),
    };

    // S1–S12 (кроме S5) из ТЗ 6.5.
    [Theory]
    [InlineData(null,          "2027-03-10", 21, 0, 0, 1, 1, MarkOutcome.Completed)]        // S1
    [InlineData("2027-03-09",  "2027-03-10", 21, 3, 5, 4, 5, MarkOutcome.Completed)]        // S2
    [InlineData("2027-03-10",  "2027-03-10", 21, 3, 5, 3, 5, MarkOutcome.AlreadyDoneToday)] // S3
    [InlineData("2027-03-08",  "2027-03-10", 21, 7, 7, 1, 7, MarkOutcome.Completed)]        // S4
    [InlineData("2027-01-31",  "2027-02-01", 21, 4, 5, 5, 5, MarkOutcome.Completed)]        // S6
    [InlineData("2028-02-28",  "2028-02-29", 21, 2, 5, 3, 5, MarkOutcome.Completed)]        // S7
    [InlineData("2028-02-29",  "2028-03-01", 21, 2, 5, 3, 5, MarkOutcome.Completed)]        // S8
    [InlineData("2026-12-31",  "2027-01-01", 21, 9, 9, 10, 10, MarkOutcome.Completed)]      // S9
    [InlineData("2027-03-09",  "2027-03-10", 21, 20, 20, 21, 21, MarkOutcome.GoalReached)]  // S10
    [InlineData("2027-03-09",  "2027-03-10", 21, 21, 21, 22, 22, MarkOutcome.Completed)]    // S11
    [InlineData("2027-03-09",  "2027-03-10", 5, 4, 4, 5, 5, MarkOutcome.GoalReached)]       // S12
    public void ApplyMark_Scenarios(string? last, string today, int goal,
        int curBefore, int bestBefore, int curAfter, int bestAfter, MarkOutcome expected)
    {
        var habit = Make(last, goal, curBefore, bestBefore);

        var outcome = HabitRules.ApplyMark(habit, D(today));

        Assert.Equal(expected, outcome);
        Assert.Equal(curAfter, habit.CurrentStreak);
        Assert.Equal(bestAfter, habit.BestStreak);
    }

    // S5: исключение ClockMovedBack, данные не меняются.
    [Fact]
    public void ApplyMark_ClockMovedBack_Throws_AndKeepsData()
    {
        var habit = Make("2027-03-11", 21, 3, 5);

        var ex = Assert.Throws<HabitException>(() => HabitRules.ApplyMark(habit, D("2027-03-10")));

        Assert.Equal(HabitErrorKind.ClockMovedBack, ex.Kind);
        Assert.Equal(3, habit.CurrentStreak);
        Assert.Equal(5, habit.BestStreak);
        Assert.Equal(D("2027-03-11"), habit.LastCompletedDate);
    }

    // E1–E5 из ТЗ 6.2, today = 10.03.
    [Theory]
    [InlineData(null,          0, 0, false)]  // E1
    [InlineData("2027-03-10",  5, 5, false)]  // E2
    [InlineData("2027-03-09",  5, 5, false)]  // E3
    [InlineData("2027-03-08",  5, 0, true)]   // E4
    [InlineData("2027-01-01", 12, 0, true)]   // E5
    public void EffectiveStreak_Scenarios(string? last, int cur, int expected, bool broken)
    {
        var habit = Make(last, 21, cur, cur);
        var today = D("2027-03-10");

        Assert.Equal(expected, HabitRules.EffectiveStreak(habit, today));
        Assert.Equal(broken, HabitRules.IsStreakBroken(habit, today));
    }

    // Прогресс: проценты и достигнутость цели.
    [Theory]
    [InlineData(21, 0, 0, false)]
    [InlineData(21, 7, 33, false)]
    [InlineData(21, 21, 100, true)]
    [InlineData(21, 25, 100, true)]
    [InlineData(7, 7, 100, true)]
    [InlineData(100, 50, 50, false)]
    public void Progress_PercentAndGoal(int goal, int cur, int percent, bool reached)
    {
        var habit = Make("2027-03-10", goal, cur, cur);
        var today = D("2027-03-10");

        Assert.Equal(percent, HabitRules.Percent(habit, today));
        Assert.Equal(reached, HabitRules.IsGoalReached(habit, today));
    }

    [Fact]
    public void Progress_ZeroWhenNeverDone()
    {
        var habit = Make(null, 21, 0, 0);
        Assert.Equal(0.0, HabitRules.Progress(habit, D("2027-03-10")));
    }

    [Fact]
    public void Progress_CappedAtOneWhenOverGoal()
    {
        var habit = Make("2027-03-10", 21, 25, 25);
        Assert.Equal(1.0, HabitRules.Progress(habit, D("2027-03-10")));
    }

    [Fact]
    public void Progress_ZeroOnCorruptedGoal()
    {
        var habit = Make("2027-03-10", 0, 5, 5);
        Assert.Equal(0.0, HabitRules.Progress(habit, D("2027-03-10")));
    }

    [Fact]
    public void IsDoneToday_TrueOnlySameDate()
    {
        var habit = Make("2027-03-10", 21, 1, 1);
        Assert.True(HabitRules.IsDoneToday(habit, D("2027-03-10")));
        Assert.False(HabitRules.IsDoneToday(habit, D("2027-03-11")));
    }

    [Fact]
    public void ApplyMark_UsesClockToday()
    {
        var clock = new FakeClock(D("2027-03-10"));
        var habit = Make(null, 21, 0, 0);

        var outcome = HabitRules.ApplyMark(habit, clock.Today);

        Assert.Equal(MarkOutcome.Completed, outcome);
        Assert.Equal(1, habit.CurrentStreak);
    }
}