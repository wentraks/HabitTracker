namespace HabitTracker.Services;

/// <summary>Одноразовое сообщение для показа на следующем экране (N01 после возврата).</summary>
public sealed class PendingStatus
{
    private string? _message;
    public void Set(string message) => _message = message;
    public string? Take()
    {
        var m = _message;
        _message = null;
        return m;
    }
}