namespace HabitTracker.Core.Texts;

/// <summary>Чистые методы формирования текстов (ТЗ 5.5). Покрыты тестами.</summary>
public static class HabitTexts
{
    /// <summary>Склонение «день / дня / дней» по правилам русского языка.</summary>
    public static string DaysText(int n)
    {
        int lastTwo = n % 100;
        if (lastTwo is >= 11 and <= 14) return "дней";

        return (n % 10) switch
        {
            1 => "день",
            >= 2 and <= 4 => "дня",
            _ => "дней",
        };
    }

    /// <summary>«Серия: N день/дня/дней».</summary>
    public static string StreakText(int n) => $"Серия: {n} {DaysText(n)}";

    /// <summary>«N из M дн.» для индикатора прогресса.</summary>
    public static string ProgressText(int effective, int goal) => $"{effective} из {goal} дн.";
}