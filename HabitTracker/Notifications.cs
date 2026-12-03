namespace HabitTracker;

/// <summary>Единый каталог текстов уведомлений N01–N16 (ТЗ 9.2–9.4).</summary>
public static class Notifications
{
    public const string TitleError = "Ошибка";
    public const string TitleSuccess = "Успех";
    public const string TitleConfirm = "Подтверждение";
    public const string ButtonOk = "OK";
    public const string ButtonRetry = "Повторить";
    public const string ButtonDelete = "Удалить";
    public const string ButtonCancel = "Отмена";
    public const string ButtonDiscard = "Отменить ввод";
    public const string ButtonContinue = "Продолжить";

    public static string N01(string name) => $"Привычка «{name}» добавлена";
    public static string N02(int streak) => $"Отлично! Серия: {streak} {Core.Texts.HabitTexts.DaysText(streak)}";
    public const string N03 = "Сегодня эта привычка уже отмечена";
    public static string N04(string name, int goal) => $"Поздравляем! Цель «{name}» — {goal} {Core.Texts.HabitTexts.DaysText(goal)} подряд — достигнута!";
    public const string N05 = "Серия прервана — начните снова сегодня";
    public static string N06(string name) => $"Удалить привычку «{name}»? Серия и прогресс будут потеряны.";
    public static string N07(string name) => $"Привычка «{name}» удалена";
    // N08 — inline, тексты из Core.HabitValidation
    public const string N09 = "Не удалось загрузить привычки. Повторите попытку.";
    public const string N10 = "Не удалось сохранить изменения. Повторите попытку.";
    public const string N11 = "Дата на устройстве раньше последней отметки. Проверьте настройки даты и времени.";
    public const string N12 = "Привычка с таким названием уже есть";
    public const string N13 = "Отменить ввод? Введённые данные будут потеряны.";
    public const string N14 = "Привычек пока нет. Добавьте первую!";
    public const string N15 = "Достигнут предел: 30 привычек. Удалите ненужные, чтобы добавить новые.";
    public const string N16 = "Привычка не найдена. Список обновлён.";
}