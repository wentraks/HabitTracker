namespace HabitTracker.Core.Catalogs;

/// <summary>
/// Справочник иконок (ТЗ 5.2). В БД хранится ключ, а не эмодзи:
/// справочник можно менять без миграции данных.
/// </summary>
public static class HabitIcons
{
    public const string Default = "book";

    /// <summary>Все варианты: ключ, эмодзи, название для Picker.</summary>
    public static readonly IReadOnlyList<(string Key, string Glyph, string Title)> All = new[]
    {
        ("water", "💧", "Вода"),
        ("run",   "🏃", "Бег"),
        ("book",  "📚", "Чтение"),
        ("yoga",  "🧘", "Медитация"),
        ("sleep", "💤", "Сон"),
        ("food",  "🥗", "Питание"),
        ("write", "✍️", "Письмо"),
        ("music", "🎸", "Музыка"),
    };

    /// <summary>
    /// Эмодзи по ключу. Неизвестный ключ → значение по умолчанию
    /// (устойчивость к повреждённым данным, ТЗ 5.2 и 10.3).
    /// </summary>
    public static string GetGlyph(string key)
    {
        string defaultGlyph = All[0].Glyph;

        foreach (var option in All)
        {
            if (option.Key == Default)
                defaultGlyph = option.Glyph;

            if (option.Key == key)
                return option.Glyph;
        }

        // Ключ не найден — возвращаем иконку по умолчанию.
        return defaultGlyph;
    }
}