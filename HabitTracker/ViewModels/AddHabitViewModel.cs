using System.Windows.Input;
using HabitTracker.Mvvm;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

public sealed class AddHabitViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;
    public ICommand CancelCommand { get; }

    public AddHabitViewModel(INavigationService navigation)
    {
        _navigation = navigation;
        CancelCommand = new AsyncRelayCommand(() => _navigation.GoBackAsync());
    }
}