using Microsoft.Maui.Controls;

namespace HabitTracker.Services;

public sealed class ShellNavigationService : INavigationService
{
    private int _navigating;

    public async Task GoToAddHabitAsync()
    {
        // Защита от двойного «+» (ТЗ 8.3).
        if (Interlocked.CompareExchange(ref _navigating, 1, 0) != 0) return;
        try { await Shell.Current.GoToAsync("add-habit"); }
        finally { Interlocked.Exchange(ref _navigating, 0); }
    }

    public Task GoToHabitsAsync() => Shell.Current.GoToAsync("//habits");
    public Task GoBackAsync() => Shell.Current.GoToAsync("..");
}