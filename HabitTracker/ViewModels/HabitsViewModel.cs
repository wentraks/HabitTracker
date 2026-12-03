using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using HabitTracker.Core.Abstractions;
using HabitTracker.Core.Errors;
using HabitTracker.Core.Models;
using HabitTracker.Core.Sorting;
using HabitTracker.Mvvm;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

public sealed class HabitsViewModel : BaseViewModel
{
    private readonly IHabitService _service;
    private readonly IClock _clock;
    private readonly IDialogService _dialog;
    private readonly INavigationService _navigation;
    private readonly PendingStatus _pending;

    public ObservableCollection<HabitCardModel> Habits { get; } = new();

    private bool _isLoading;
    public bool IsLoading { get => _isLoading; set => SetProperty(ref _isLoading, value); }

    private string _summaryText = string.Empty;
    public string SummaryText { get => _summaryText; set => SetProperty(ref _summaryText, value); }

    public bool IsEmpty => Habits.Count == 0;
    public bool HasItems => Habits.Count > 0;

    public ICommand LoadCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand MarkCommand { get; }
    public ICommand DeleteCommand { get; }

    public HabitsViewModel(IHabitService service, IClock clock, IDialogService dialog,
        INavigationService navigation, PendingStatus pending)
    {
        _service = service; _clock = clock; _dialog = dialog; _navigation = navigation; _pending = pending;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        RefreshCommand = new AsyncRelayCommand(LoadAsync);
        AddCommand = new AsyncRelayCommand(() => _navigation.GoToAddHabitAsync());
        MarkCommand = new AsyncRelayCommand<HabitCardModel>(MarkAsync);
        DeleteCommand = new AsyncRelayCommand<HabitCardModel>(DeleteAsync);
    }

    public async Task LoadAsync()
    {
        try
        {
            IsLoading = true;
            BannerMessage = null;
            var habits = await _service.GetAllAsync();
            var sorted = HabitSorting.SortForMainList(habits, _clock.Today);
            Habits.Clear();
            foreach (var h in sorted) Habits.Add(new HabitCardModel(h, _clock.Today));
            UpdateSummary();

            var pending = _pending.Take();
            if (pending is not null) ShowStatus(pending);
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

    private async Task MarkAsync(HabitCardModel? card)
    {
        if (card is null) return;
        await RunSafeAsync(async () =>
        {
            card.IsBusy = true;
            try
            {
                var result = await _service.MarkCompletedTodayAsync(card.Id);
                card.UpdateFrom(result.Habit, _clock.Today);
                Resort();
                UpdateSummary();

                switch (result.Outcome)
                {
                    case MarkOutcome.Completed:
                        ShowStatus(Notifications.N02(result.Habit.CurrentStreak));
                        break;
                    case MarkOutcome.AlreadyDoneToday:
                        ShowStatus(Notifications.N03);
                        break;
                    case MarkOutcome.GoalReached:
                        ShowStatus(Notifications.N02(result.Habit.CurrentStreak));
                        await _dialog.AlertAsync(Notifications.TitleSuccess,
                            Notifications.N04(result.Habit.Name, result.Habit.GoalDays));
                        break;
                }
            }
            finally
            {
                card.IsBusy = false;
            }
        },
        onExpected: async ex =>
        {
            switch (ex.Kind)
            {
                case HabitErrorKind.ClockMovedBack:
                    await _dialog.AlertAsync(Notifications.TitleError, Notifications.N11);
                    break;
                case HabitErrorKind.NotFound:
                    ShowStatus(Notifications.N16);
                    await LoadAsync();
                    break;
                default:
                    BannerMessage = Notifications.N10;
                    break;
            }
        });
    }

    private async Task DeleteAsync(HabitCardModel? card)
    {
        if (card is null) return;
        bool confirm = await _dialog.ConfirmAsync(Notifications.TitleConfirm,
            Notifications.N06(card.Name), Notifications.ButtonDelete, Notifications.ButtonCancel);
        if (!confirm) return;

        await RunSafeAsync(async () =>
        {
            await _service.DeleteAsync(card.Id);
            Habits.Remove(card);
            UpdateSummary();
            ShowStatus(Notifications.N07(card.Name));
        },
        onExpected: async ex =>
        {
            if (ex.Kind == HabitErrorKind.NotFound)
            {
                ShowStatus(Notifications.N16);
                await LoadAsync();
            }
            else
            {
                BannerMessage = Notifications.N10;
            }
        });
    }

    private void Resort()
    {
        var ordered = Habits
            .OrderBy(c => c.IsDoneToday)
            .ThenByDescending(c => c.EffectiveStreak)
            .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        for (int i = 0; i < ordered.Count; i++)
        {
            int old = Habits.IndexOf(ordered[i]);
            if (old != i) Habits.Move(old, i);
        }
    }

    private void UpdateSummary()
    {
        int total = Habits.Count;
        int done = Habits.Count(c => c.IsDoneToday);
        SummaryText = $"Сегодня выполнено: {done} из {total}";
        OnPropertyChanged(nameof(IsEmpty));
        OnPropertyChanged(nameof(HasItems));
    }
}