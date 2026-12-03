using HabitTracker.ViewModels;

namespace HabitTracker.Pages;

public partial class AddHabitPage : ContentPage
{
    public AddHabitPage(AddHabitViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}