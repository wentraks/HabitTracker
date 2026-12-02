using HabitTracker.Core.Abstractions;
using HabitTracker.Core.Errors;
using HabitTracker.Core.Models;
using HabitTracker.Core.Rules;
using HabitTracker.Core.Statistics;
using HabitTracker.Core.Validation;

namespace HabitTracker.Core.Services;

/// <summary>Бизнес-слой (ТЗ 4.3). Не знает о MAUI и SQLite.</summary>
public sealed class HabitService : IHabitService
{
    public const int MaxHabits = 30;
    private readonly IHabitRepository _repository;
    private readonly IClock _clock;

    public HabitService(IHabitRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public Task<IReadOnlyList<Habit>> GetAllAsync() => Wrap(() => _repository.GetAllAsync());

    public async Task<Habit> AddAsync(NewHabit request)
    {
        var errors = HabitValidation.Validate(request);
        if (errors.Count > 0)
            throw new HabitException(HabitErrorKind.ValidationFailed, "Нарушены правила ввода.", errors);

        string name = HabitValidation.NormalizeName(request.Name);
        var all = await GetAllAsync();

        if (all.Count >= MaxHabits)
            throw new HabitException(HabitErrorKind.LimitReached, "Достигнут предел количества привычек.");
        if (all.Any(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase)))
            throw new HabitException(HabitErrorKind.DuplicateName, "Привычка с таким названием уже есть.");

        var habit = new Habit
        {
            Name = name,
            Description = request.Description,
            IconKey = request.IconKey,
            ColorKey = request.ColorKey,
            GoalDays = request.GoalDays,
            CreatedAt = _clock.Today,
        };
        habit.Id = await Wrap(() => _repository.InsertAsync(habit));
        return habit;
    }

    public async Task<MarkResult> MarkCompletedTodayAsync(int habitId)
    {
        var habit = await Wrap(() => _repository.GetByIdAsync(habitId))
            ?? throw new HabitException(HabitErrorKind.NotFound, "Привычка не найдена.");

        var outcome = HabitRules.ApplyMark(habit, _clock.Today);
        if (outcome != MarkOutcome.AlreadyDoneToday)
            await Wrap(() => _repository.UpdateAsync(habit));

        return new MarkResult(outcome, habit);
    }

    public async Task DeleteAsync(int habitId)
    {
        _ = await Wrap(() => _repository.GetByIdAsync(habitId))
            ?? throw new HabitException(HabitErrorKind.NotFound, "Привычка не найдена.");
        await Wrap(() => _repository.DeleteAsync(habitId));
    }

    public async Task<HabitStatistics> GetStatisticsAsync()
        => HabitStatisticsCalculator.Calculate(await GetAllAsync(), _clock.Today);

    // Технические сбои → Storage; ожидаемые HabitException пробрасываем как есть.
    private static async Task Wrap(Func<Task> op)
    {
        try { await op(); }
        catch (HabitException) { throw; }
        catch (Exception ex) { throw new HabitException(HabitErrorKind.Storage, "Сбой хранилища.", inner: ex); }
    }

    private static async Task<T> Wrap<T>(Func<Task<T>> op)
    {
        try { return await op(); }
        catch (HabitException) { throw; }
        catch (Exception ex) { throw new HabitException(HabitErrorKind.Storage, "Сбой хранилища.", inner: ex); }
    }
}