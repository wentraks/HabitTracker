using HabitTracker.ViewModels;

namespace HabitTracker.Pages;

public partial class AddHabitPage : ContentPage
{
    private readonly AddHabitViewModel _vm;

    public AddHabitPage(AddHabitViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        Shell.SetBackButtonBehavior(this, new BackButtonBehavior { Command = _vm.CancelCommand });
    }

    private void OnNameUnfocused(object? sender, FocusEventArgs e) => _vm.NotifyNameUnfocused();
}