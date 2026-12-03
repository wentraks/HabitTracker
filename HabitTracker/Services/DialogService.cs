using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace HabitTracker.Services;

public sealed class DialogService : IDialogService
{
    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
        => MainThread.InvokeOnMainThreadAsync(() => Shell.Current.DisplayAlertAsync(title, message, accept, cancel));

    public Task AlertAsync(string title, string message, string close = "OK")
        => MainThread.InvokeOnMainThreadAsync(() => Shell.Current.DisplayAlertAsync(title, message, close));
}