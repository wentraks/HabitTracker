namespace HabitTracker.Core.Models;

/// <summary>
/// Вариант для Picker: ключ (хранится в БД) и название (видит пользователь).
/// Индекс Picker не сохраняем — данные не ломаются при изменении порядка справочника (ТЗ 16).
/// </summary>
public sealed record PickerOption(string Key, string Title);