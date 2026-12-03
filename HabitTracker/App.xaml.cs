using HabitTracker.Services;

namespace HabitTracker;

public partial class App : Application
{
    private readonly IThemeService _theme;

    public App(IThemeService theme)
    {
        InitializeComponent();
        _theme = theme;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override void OnStart()
    {
        base.OnStart();
        _theme.ApplySaved();
    }
}