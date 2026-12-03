using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using HabitTracker.Core.Errors;
using Microsoft.Maui.ApplicationModel;

namespace HabitTracker.Mvvm;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private bool _isBusy;
    public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }

    private string? _bannerMessage;
    public string? BannerMessage
    {
        get => _bannerMessage;
        set { if (SetProperty(ref _bannerMessage, value)) OnPropertyChanged(nameof(HasError)); }
    }
    public bool HasError => BannerMessage is not null;

    private string? _statusMessage;
    public string? StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

    private CancellationTokenSource? _statusCts;
    protected void ShowStatus(string message)
    {
        _statusCts?.Cancel();
        _statusCts = new CancellationTokenSource();
        StatusMessage = message;
        _ = HideStatusAsync(_statusCts.Token);
    }

    private async Task HideStatusAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(3000, token);
            if (!token.IsCancellationRequested)
                MainThread.BeginInvokeOnMainThread(() => StatusMessage = null);
        }
        catch (TaskCanceledException) { }
    }

    /// <summary>Единая защита команд (ТЗ 10.1): ожидаемые ошибки — обработчику, прочие — N10 + журнал.</summary>
    protected async Task RunSafeAsync(Func<Task> operation, Func<HabitException, Task>? onExpected = null)
    {
        try
        {
            IsBusy = true;
            BannerMessage = null;
            await operation();
        }
        catch (HabitException ex)
        {
            if (onExpected != null) await onExpected(ex);
            else BannerMessage = Notifications.N10;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            BannerMessage = Notifications.N10;
        }
        finally
        {
            IsBusy = false;
        }
    }
}