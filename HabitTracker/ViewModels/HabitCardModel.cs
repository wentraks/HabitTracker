using System.ComponentModel;
using System.Runtime.CompilerServices;
using HabitTracker.Core.Catalogs;
using HabitTracker.Core.Models;
using HabitTracker.Core.Rules;
using HabitTracker.Core.Texts;

namespace HabitTracker.ViewModels;

/// <summary>Карточка привычки на сегодня (ТЗ 5.5). INPC — обновляется только одна карточка.</summary>
public sealed class HabitCardModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public HabitCardModel(Habit habit, DateTime today) => UpdateFrom(habit, today);

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Glyph { get; private set; } = string.Empty;
    public string ColorHex { get; private set; } = string.Empty;
    public int GoalDays { get; private set; }

    private int _effectiveStreak;
    public int EffectiveStreak { get => _effectiveStreak; private set => Set(ref _effectiveStreak, value); }

    private double _progress;
    public double Progress { get => _progress; private set => Set(ref _progress, value); }

    private string _progressText = string.Empty;
    public string ProgressText { get => _progressText; private set => Set(ref _progressText, value); }

    private string _streakText = string.Empty;
    public string StreakText { get => _streakText; private set => Set(ref _streakText, value); }

    private bool _isDoneToday;
    public bool IsDoneToday
    {
        get => _isDoneToday;
        private set { if (Set(ref _isDoneToday, value)) { OnChanged(nameof(ButtonText)); OnChanged(nameof(CanMark)); } }
    }

    private bool _isStreakBroken;
    public bool IsStreakBroken { get => _isStreakBroken; private set => Set(ref _isStreakBroken, value); }

    private bool _isGoalReached;
    public bool IsGoalReached { get => _isGoalReached; private set => Set(ref _isGoalReached, value); }

    public string ButtonText => IsDoneToday ? "Выполнено сегодня ✓" : "Отметить сегодня";
    public bool CanMark => !IsDoneToday && !IsBusy;

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set { if (Set(ref _isBusy, value)) OnChanged(nameof(CanMark)); }
    }

    /// <summary>Пересчитать карточку из обновлённой привычки.</summary>
    public void UpdateFrom(Habit habit, DateTime today)
    {
        Id = habit.Id;
        Name = habit.Name;
        Glyph = HabitIcons.GetGlyph(habit.IconKey);
        ColorHex = HabitColors.GetHex(habit.ColorKey);
        GoalDays = habit.GoalDays;

        EffectiveStreak = HabitRules.EffectiveStreak(habit, today);
        Progress = HabitRules.Progress(habit, today);
        ProgressText = HabitTexts.ProgressText(EffectiveStreak, GoalDays);
        StreakText = HabitTexts.StreakText(EffectiveStreak);
        IsDoneToday = HabitRules.IsDoneToday(habit, today);
        IsStreakBroken = HabitRules.IsStreakBroken(habit, today);
        IsGoalReached = HabitRules.IsGoalReached(habit, today);

        OnChanged(nameof(Id));
        OnChanged(nameof(Name));
        OnChanged(nameof(Glyph));
        OnChanged(nameof(ColorHex));
        OnChanged(nameof(GoalDays));
    }

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnChanged(name);
        return true;
    }

    private void OnChanged(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}