using System.Windows.Input;
using HabitTracker.Core.Abstractions;
using HabitTracker.Core.Catalogs;
using HabitTracker.Core.Errors;
using HabitTracker.Core.Models;
using HabitTracker.Core.Texts;
using HabitTracker.Core.Validation;
using HabitTracker.Mvvm;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

public sealed class AddHabitViewModel : BaseViewModel
{
    private readonly IHabitService _service;
    private readonly IClock _clock;
    private readonly IDialogService _dialog;
    private readonly INavigationService _navigation;
    private readonly PendingStatus _pending;

    private bool _nameTouched;
    private bool _saveAttempted;

    public IReadOnlyList<PickerOption> Icons { get; } =
        HabitIcons.All.Select(o => new PickerOption(o.Key, o.Title)).ToList();
    public IReadOnlyList<PickerOption> Colors { get; } =
        HabitColors.All.Select(o => new PickerOption(o.Key, o.Title)).ToList();
    public IReadOnlyList<PickerOption> Goals { get; } =
        HabitValidation.AllowedGoalDays.Select(d => new PickerOption(d.ToString(), $"{d} {HabitTexts.DaysText(d)}")).ToList();

    public HabitCardModel Preview { get; }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AddHabitViewModel(IHabitService service, IClock clock, IDialogService dialog,
        INavigationService navigation, PendingStatus pending)
    {
        _service = service; _clock = clock; _dialog = dialog; _navigation = navigation; _pending = pending;

        _selectedIcon = Icons.First(o => o.Key == HabitIcons.Default);
        _selectedColor = Colors.First(o => o.Key == HabitColors.Default);
        _selectedGoal = Goals.First(o => o.Key == "21");

        Preview = new HabitCardModel(BuildHabit(), _clock.Today);
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        CancelCommand = new AsyncRelayCommand(CancelAsync);
    }

    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value))
            {
                OnPropertyChanged(nameof(NameCountText));
                NameError = null;
                if (_nameTouched || _saveAttempted) ValidateNameLive();
                RefreshPreview();
            }
        }
    }

    private string _description = string.Empty;
    public string Description
    {
        get => _description;
        set
        {
            if (SetProperty(ref _description, value))
            {
                OnPropertyChanged(nameof(DescriptionCountText));
                DescriptionError = null;
            }
        }
    }

    private PickerOption _selectedIcon;
    public PickerOption SelectedIcon { get => _selectedIcon; set { if (SetProperty(ref _selectedIcon, value)) RefreshPreview(); } }

    private PickerOption _selectedColor;
    public PickerOption SelectedColor { get => _selectedColor; set { if (SetProperty(ref _selectedColor, value)) RefreshPreview(); } }

    private PickerOption _selectedGoal;
    public PickerOption SelectedGoal { get => _selectedGoal; set { if (SetProperty(ref _selectedGoal, value)) RefreshPreview(); } }

    private string? _nameError;
    public string? NameError { get => _nameError; set => SetProperty(ref _nameError, value); }

    private string? _descriptionError;
    public string? DescriptionError { get => _descriptionError; set => SetProperty(ref _descriptionError, value); }

    public string NameCountText => $"Введено {Name.Length} из 50";
    public string DescriptionCountText => $"Введено {Description.Length} из 200";

    private bool IsDirty =>
        !string.IsNullOrEmpty(Name) || !string.IsNullOrEmpty(Description) ||
        SelectedIcon.Key != HabitIcons.Default || SelectedColor.Key != HabitColors.Default || SelectedGoal.Key != "21";

    /// <summary>Вызывается из code-behind при потере фокуса полем названия.</summary>
    public void NotifyNameUnfocused()
    {
        _nameTouched = true;
        ValidateNameLive();
    }

    private void ValidateNameLive()
    {
        var n = HabitValidation.NormalizeName(Name);
        NameError = n.Length == 0 ? HabitValidation.NameEmpty
            : n.Length < 3 ? HabitValidation.NameTooShort
            : n.Length > 50 ? HabitValidation.NameTooLong
            : null;
    }

    private Habit BuildHabit() => new()
    {
        Name = Name,
        Description = Description,
        IconKey = SelectedIcon.Key,
        ColorKey = SelectedColor.Key,
        GoalDays = int.Parse(SelectedGoal.Key),
    };

    private void RefreshPreview() => Preview.UpdateFrom(BuildHabit(), _clock.Today);

    private async Task SaveAsync()
    {
        await RunSafeAsync(async () =>
        {
            var request = new NewHabit(Name, Description, SelectedIcon.Key, SelectedColor.Key, int.Parse(SelectedGoal.Key));
            var habit = await _service.AddAsync(request);
            _pending.Set(Notifications.N01(habit.Name));
            await _navigation.GoBackAsync();
        },
        onExpected: async ex =>
        {
            switch (ex.Kind)
            {
                case HabitErrorKind.ValidationFailed:
                    _saveAttempted = true;
                    NameError = ex.FieldErrors.TryGetValue("Name", out var n) ? n : null;
                    DescriptionError = ex.FieldErrors.TryGetValue("Description", out var d) ? d : null;
                    break;
                case HabitErrorKind.DuplicateName:
                    _saveAttempted = true;
                    NameError = Notifications.N12;
                    break;
                case HabitErrorKind.LimitReached:
                    await _dialog.AlertAsync(Notifications.TitleError, Notifications.N15);
                    break;
                default:
                    BannerMessage = Notifications.N10;
                    break;
            }
        });
    }

    private async Task CancelAsync()
    {
        if (IsDirty)
        {
            bool discard = await _dialog.ConfirmAsync(Notifications.TitleConfirm, Notifications.N13,
                Notifications.ButtonDiscard, Notifications.ButtonContinue);
            if (!discard) return;
        }
        await _navigation.GoBackAsync();
    }
}