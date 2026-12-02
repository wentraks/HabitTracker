using HabitTracker.Core.Models;
using HabitTracker.Core.Sorting;
using Xunit;

namespace HabitTracker.Tests;

public class HabitSortingTests
{
    private static readonly DateTime Today = new(2027, 3, 10);

    private static Habit Active(string name, int streak) => new()
    { Name = name, GoalDays = 21, CurrentStreak = streak, BestStreak = streak, LastCompletedDate = Today.AddDays(-1) };
    private static Habit Done(string name, int streak) => new()
    { Name = name, GoalDays = 21, CurrentStreak = streak, BestStreak = streak, LastCompletedDate = Today };
    private static Habit Broken(string name, int streak) => new()
    { Name = name, GoalDays = 21, CurrentStreak = streak, BestStreak = streak, LastCompletedDate = Today.AddDays(-3) };
    private static Habit Never(string name) => new() { Name = name, LastCompletedDate = null };

    private static string[] Names(IReadOnlyList<Habit> list) => list.Select(h => h.Name).ToArray();

    [Fact]
    public void NotDone_BeforeDone()
    {
        var sorted = HabitSorting.SortForMainList(new[] { Done("done", 50), Active("low", 1), Active("high", 5) }, Today);
        Assert.Equal(new[] { "high", "low", "done" }, Names(sorted));
    }

    [Fact]
    public void NotDone_StreakDescending()
    {
        var sorted = HabitSorting.SortForMainList(new[] { Active("a", 2), Active("b", 9) }, Today);
        Assert.Equal(new[] { "b", "a" }, Names(sorted));
    }

    [Fact]
    public void SameStreak_ByName_CaseInsensitive()
    {
        var sorted = HabitSorting.SortForMainList(new[] { Active("banana", 3), Active("Apple", 3) }, Today);
        Assert.Equal(new[] { "Apple", "banana" }, Names(sorted));
    }

    [Fact]
    public void Broken_AfterActive_BeforeDone()
    {
        var sorted = HabitSorting.SortForMainList(new[] { Active("active", 1), Broken("broken", 9), Done("done", 1) }, Today);
        Assert.Equal(new[] { "active", "broken", "done" }, Names(sorted));
    }

    [Fact]
    public void NeverDone_GroupsWithNotDone()
    {
        var sorted = HabitSorting.SortForMainList(new[] { Never("new"), Active("a", 1) }, Today);
        Assert.Equal(new[] { "a", "new" }, Names(sorted));
    }

    [Fact]
    public void Empty_ReturnsEmpty()
        => Assert.Empty(HabitSorting.SortForMainList(Array.Empty<Habit>(), Today));
}