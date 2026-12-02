using HabitTracker.Core.Errors;
using HabitTracker.Core.Models;
using HabitTracker.Core.Services;
using HabitTracker.Tests.Doubles;
using Xunit;

namespace HabitTracker.Tests;

public class HabitServiceTests
{
    private static readonly DateTime Today = new(2027, 3, 10);

    private static (HabitService svc, InMemoryHabitRepository repo, FakeClock clock) Make()
    {
        var repo = new InMemoryHabitRepository();
        var clock = new FakeClock(Today);
        return (new HabitService(repo, clock), repo, clock);
    }

    private static NewHabit Req(string name = "Пить воду") => new(name, "", "water", "blue", 21);

    [Fact]
    public async Task Add_Valid_AssignsId_AndCreatedAtFromClock()
    {
        var (svc, _, _) = Make();
        var habit = await svc.AddAsync(Req());
        Assert.True(habit.Id > 0);
        Assert.Equal(Today, habit.CreatedAt);
        Assert.Equal(0, habit.CurrentStreak);
    }

    [Fact]
    public async Task Add_Duplicate_CaseInsensitive_Throws()
    {
        var (svc, _, _) = Make();
        await svc.AddAsync(Req("Пить воду"));
        var ex = await Assert.ThrowsAsync<HabitException>(() => svc.AddAsync(Req("пить воду")));
        Assert.Equal(HabitErrorKind.DuplicateName, ex.Kind);
    }

    [Fact]
    public async Task Add_Limit30_Throws()
    {
        var (svc, repo, _) = Make();
        for (int i = 0; i < 30; i++) repo.Seed(new Habit { Name = $"H{i}" });
        var ex = await Assert.ThrowsAsync<HabitException>(() => svc.AddAsync(Req("New")));
        Assert.Equal(HabitErrorKind.LimitReached, ex.Kind);
    }

    [Fact]
    public async Task Add_Validation_FieldErrors()
    {
        var (svc, _, _) = Make();
        var ex = await Assert.ThrowsAsync<HabitException>(() => svc.AddAsync(Req("")));
        Assert.Equal(HabitErrorKind.ValidationFailed, ex.Kind);
        Assert.True(ex.FieldErrors.ContainsKey("Name"));
    }

    [Fact]
    public async Task Mark_First_Completed()
    {
        var (svc, _, _) = Make();
        var h = await svc.AddAsync(Req());
        var res = await svc.MarkCompletedTodayAsync(h.Id);
        Assert.Equal(MarkOutcome.Completed, res.Outcome);
        Assert.Equal(1, res.Habit.CurrentStreak);
    }

    [Fact]
    public async Task Mark_SameDay_AlreadyDone()
    {
        var (svc, _, _) = Make();
        var h = await svc.AddAsync(Req());
        await svc.MarkCompletedTodayAsync(h.Id);
        var res = await svc.MarkCompletedTodayAsync(h.Id);
        Assert.Equal(MarkOutcome.AlreadyDoneToday, res.Outcome);
        Assert.Equal(1, res.Habit.CurrentStreak);
    }

    [Fact]
    public async Task Mark_GoalReached()
    {
        var (svc, repo, _) = Make();
        repo.Seed(new Habit { Name = "G", GoalDays = 7, CurrentStreak = 6, BestStreak = 6, LastCompletedDate = Today.AddDays(-1) });
        var res = await svc.MarkCompletedTodayAsync(1);
        Assert.Equal(MarkOutcome.GoalReached, res.Outcome);
        Assert.Equal(7, res.Habit.CurrentStreak);
    }

    [Fact]
    public async Task Mark_NotFound_Throws()
    {
        var (svc, _, _) = Make();
        var ex = await Assert.ThrowsAsync<HabitException>(() => svc.MarkCompletedTodayAsync(999));
        Assert.Equal(HabitErrorKind.NotFound, ex.Kind);
    }

    [Fact]
    public async Task Mark_ClockMovedBack_Throws_AndKeepsData()
    {
        var (svc, repo, clock) = Make();
        repo.Seed(new Habit { Name = "C", CurrentStreak = 3, BestStreak = 5, LastCompletedDate = Today });
        clock.SetToday(Today.AddDays(-1));
        var ex = await Assert.ThrowsAsync<HabitException>(() => svc.MarkCompletedTodayAsync(1));
        Assert.Equal(HabitErrorKind.ClockMovedBack, ex.Kind);
        var stored = await repo.GetByIdAsync(1);
        Assert.Equal(3, stored!.CurrentStreak);
    }

    [Fact]
    public async Task Mark_Storage_Wrapped()
    {
        var svc = new HabitService(new ThrowingHabitRepository(), new FakeClock(Today));
        var ex = await Assert.ThrowsAsync<HabitException>(() => svc.MarkCompletedTodayAsync(1));
        Assert.Equal(HabitErrorKind.Storage, ex.Kind);
    }

    [Fact]
    public async Task Delete_Removes()
    {
        var (svc, repo, _) = Make();
        var h = await svc.AddAsync(Req());
        await svc.DeleteAsync(h.Id);
        Assert.Null(await repo.GetByIdAsync(h.Id));
    }

    [Fact]
    public async Task Delete_NotFound_Throws()
    {
        var (svc, _, _) = Make();
        var ex = await Assert.ThrowsAsync<HabitException>(() => svc.DeleteAsync(999));
        Assert.Equal(HabitErrorKind.NotFound, ex.Kind);
    }

    [Fact]
    public async Task GetAll_Storage_Wrapped()
    {
        var svc = new HabitService(new ThrowingHabitRepository(), new FakeClock(Today));
        var ex = await Assert.ThrowsAsync<HabitException>(() => svc.GetAllAsync());
        Assert.Equal(HabitErrorKind.Storage, ex.Kind);
    }
}