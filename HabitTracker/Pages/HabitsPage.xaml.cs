using HabitTracker.ViewModels;

namespace HabitTracker.Pages;

public partial class HabitsPage : ContentPage
{
    private readonly HabitsViewModel _vm;

    public HabitsPage(HabitsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadCommand.Execute(null);
        if (Window is not null) Window.Resumed += OnResumed;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (Window is not null) Window.Resumed -= OnResumed;
    }

    private void OnResumed(object? sender, EventArgs e) => _vm.LoadCommand.Execute(null);
}