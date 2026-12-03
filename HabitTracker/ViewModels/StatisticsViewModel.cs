using System.Diagnostics;
using System.Globalization;
using System.Windows.Input;
using HabitTracker.Core.Abstractions;
using HabitTracker.Core.Errors;
using HabitTracker.Core.Models;
using HabitTracker.Core.Texts;
using HabitTracker.Mvvm;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

/// <summary>Строка статистики с готовыми текстами (без логики в XAML).</summary>
public sealed record StatRowModel(
    int Id, string Name, string Glyph, string ColorHex,
    double Progress, bool IsGoalReached, string ProgressText, string PercentText);

public sealed class StatisticsViewModel : BaseViewModel
{
    private static readonly CultureInfo Ru = new("ru-RU");
    private readonly IHabitService _service;
    private readonly INavigationService _navigation;

    public ICommand LoadCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand AddCommand { get; }

    public StatisticsViewModel(IHabitService service, INavigationService navigation)
    {
        _service = service;
        _navigation = navigation;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        RefreshCommand = new AsyncRelayCommand(LoadAsync);
        AddCommand = new AsyncRelayCommand(GoAddAsync);
    }

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set { if (SetProperty(ref _isLoading, value)) OnPropertyChanged(nameof(ShowEmpty)); }
    }

    private HabitStatistics? _statistics;
    public HabitStatistics? Statistics
    {
        get => _statistics;
        set
        {
            if (SetProperty(ref _statistics, value))
            {
                OnPropertyChanged(nameof(HasData));
                OnPropertyChanged(nameof(ShowEmpty));
                OnPropertyChanged(nameof(TodayText));
                OnPropertyChanged(nameof(AverageText));
                OnPropertyChanged(nameof(LongestCurrentText));
                OnPropertyChanged(nameof(LongestEverText));
            }
        }
    }

    private IReadOnlyList<StatRowModel> _rows = Array.Empty<StatRowModel>();
    public IReadOnlyList<StatRowModel> Rows { get => _rows; set => SetProperty(ref _rows, value); }

    public bool HasData => Statistics is { TotalHabits: > 0 };
    public bool ShowEmpty => !HasData && !IsLoading;

    public string TodayText => Statistics is null ? "" : $"{Statistics.DoneToday} из {Statistics.TotalHabits}";
    public string AverageText => Statistics is null ? "" : string.Format(Ru, "Средний прогресс: {0:0.#} %", Statistics.AverageProgressPercent);
    public string LongestCurrentText => Statistics is null ? "" : $"Лучшая текущая серия: {Statistics.LongestCurrentStreak} {HabitTexts.DaysText(Statistics.LongestCurrentStreak)}";
    public string LongestEverText => Statistics is null ? "" : $"Рекорд за всё время: {Statistics.LongestEverStreak} {HabitTexts.DaysText(Statistics.LongestEverStreak)}";

    public async Task LoadAsync()
    {
        try
        {
            IsLoading = true;
            BannerMessage = null;
            var stats = await _service.GetStatisticsAsync();
            Rows = stats.Rows.Select(r => new StatRowModel(
                r.Id, r.Name, r.Glyph, r.ColorHex, r.Progress, r.IsGoalReached,
                HabitTexts.ProgressText(r.EffectiveStreak, r.GoalDays),
                $"{(int)Math.Round(r.Progress * 100, MidpointRounding.AwayFromZero)} %")).ToList();
            Statistics = stats;
        }
        catch (HabitException ex) when (ex.Kind == HabitErrorKind.Storage)
        {
            BannerMessage = Notifications.N09;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            BannerMessage = Notifications.N09;
        }
        finally
        {
            IsLoading = false;
        }
    }

    // T8: пустая статистика → вкладка «Привычки» → форма добавления.
    private async Task GoAddAsync()
    {
        await _navigation.GoToHabitsAsync();
        await _navigation.GoToAddHabitAsync();
    }
}