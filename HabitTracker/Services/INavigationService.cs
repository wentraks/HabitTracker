namespace HabitTracker.Services;

public interface INavigationService
{
    Task GoToAddHabitAsync();
    Task GoToHabitsAsync();
    Task GoBackAsync();
}