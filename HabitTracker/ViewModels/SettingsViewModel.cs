using HabitTracker.Core.Models;
using HabitTracker.Mvvm;
using HabitTracker.Services;
using Microsoft.Maui.ApplicationModel;

namespace HabitTracker.ViewModels;

public sealed class SettingsViewModel : BaseViewModel
{
    private readonly IThemeService _theme;

    public IReadOnlyList<PickerOption> Themes { get; } = new[]
    {
        new PickerOption("system", "Системная"),
        new PickerOption("light", "Светлая"),
        new PickerOption("dark", "Тёмная"),
    };

    private PickerOption _selectedTheme;
    public PickerOption SelectedTheme
    {
        get => _selectedTheme;
        set { if (SetProperty(ref _selectedTheme, value)) _theme.Apply(value.Key); }
    }

    public string VersionText { get; }

    public SettingsViewModel(IThemeService theme)
    {
        _theme = theme;
        _selectedTheme = Themes.First(t => t.Key == _theme.CurrentKey);
        VersionText = $"Версия {AppInfo.VersionString}";
    }
}