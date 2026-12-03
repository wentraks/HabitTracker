using HabitTracker.Core.Abstractions;
using HabitTracker.Core.Errors;
using HabitTracker.Core.Models;
using Microsoft.Maui.Storage;
using SQLite;

namespace HabitTracker.Data;

/// <summary>
/// Репозиторий на SQLite (ТЗ 5.7). Только CRUD, без бизнес-правил.
/// Ленивая потокобезопасная инициализация через SemaphoreSlim.
/// Технические исключения → HabitException(Storage) на границе слоя.
/// Провайдер SQLite инициализируется автоматически (sqlite-net-pcl 1.11+).
/// </summary>
public sealed class SqliteHabitRepository : IHabitRepository
{
    private readonly SQLiteAsyncConnection _connection;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private bool _initialized;

    public SqliteHabitRepository()
    {
        string path = Path.Combine(FileSystem.AppDataDirectory, "habits.db3");
        _connection = new SQLiteAsyncConnection(path);
    }

    private async Task EnsureInitializedAsync()
    {
        if (_initialized) return;
        await _initLock.WaitAsync();
        try
        {
            if (_initialized) return;
            await _connection.CreateTableAsync<Habit>();
            _initialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    public Task<IReadOnlyList<Habit>> GetAllAsync()
        => RunAsync(async () => (IReadOnlyList<Habit>)await _connection.Table<Habit>().ToListAsync());

    public Task<Habit?> GetByIdAsync(int id)
        => RunAsync(async () => (Habit?)await _connection.FindAsync<Habit>(id));

    public Task<int> InsertAsync(Habit habit)
        => RunAsync(async () => { await _connection.InsertAsync(habit); return habit.Id; });

    public Task UpdateAsync(Habit habit)
        => RunAsync(() => _connection.UpdateAsync(habit));

    public Task DeleteAsync(int id)
        => RunAsync(() => _connection.DeleteAsync<Habit>(id));

    private async Task<T> RunAsync<T>(Func<Task<T>> op)
    {
        try { await EnsureInitializedAsync(); return await op(); }
        catch (Exception ex) { throw new HabitException(HabitErrorKind.Storage, "Сбой хранилища.", inner: ex); }
    }

    private async Task RunAsync(Func<Task> op)
    {
        try { await EnsureInitializedAsync(); await op(); }
        catch (Exception ex) { throw new HabitException(HabitErrorKind.Storage, "Сбой хранилища.", inner: ex); }
    }
}