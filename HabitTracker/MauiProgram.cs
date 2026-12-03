using HabitTracker.Core.Abstractions;
using HabitTracker.Core.Services;
using HabitTracker.Data;
using HabitTracker.Services;
using Microsoft.Extensions.Logging;

namespace HabitTracker;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // ТЗ 4.4: Singleton для служб и репозитория.
        builder.Services.AddSingleton<IClock, SystemClock>();
        builder.Services.AddSingleton<IHabitRepository, SqliteHabitRepository>();
        builder.Services.AddSingleton<IHabitService, HabitService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}