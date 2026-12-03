# Итоговая самостоятельная практическая работа
## Приложение «Трекер привычек» (HabitTracker)

| | |
|---|---|
| **Дисциплина** | Разработка мобильных приложений |
| **ФИО** | Леонтьев Дмитрий |
| **Группа** | 361 |
| **Репозиторий** | https://github.com/wentraks/HabitTracker |

---

## 1. Постановка задачи

Самостоятельно спроектировать и разработать мобильное приложение для отслеживания ежедневных привычек: список, добавление с валидацией, отметка выполнения с учётом серии дней подряд, прогресс до цели, сводная статистика. Данные хранятся локально (SQLite) и сохраняются между запусками. Интерфейс на русском, светлая и тёмная темы.

## 2. Архитектура

### 2.1. Состав решения (три проекта, направление зависимостей)

```
HabitTracker (MAUI)  ──►  HabitTracker.Core  ◄──  HabitTracker.Tests
```

- **HabitTracker** — страницы XAML, ViewModel, конвертеры, SQLite-репозиторий, службы.
- **HabitTracker.Core** — модели, правила серии, валидация, статистика, сервис, интерфейсы. **Не ссылается на типы MAUI** (запрет обеспечен компилятором).
- **HabitTracker.Tests** — тесты xUnit и двойники.

### 2.2. Слои

| Слой | Обязанность |
|---|---|
| Страница (XAML) | Разметка и привязки |
| ViewModel | Состояние, команды, вызов сервисов |
| HabitService (Core) | Бизнес-правила |
| IHabitRepository | CRUD |
| IDialogService / INavigationService / IThemeService | Платформенные операции за интерфейсами |

### 2.3. Регистрация DI (MauiProgram)

| Тип | Реализация | Время жизни |
|---|---|---|
| `IClock` | `SystemClock` | Singleton |
| `IHabitRepository` | `SqliteHabitRepository` | Singleton |
| `IHabitService` | `HabitService` | Singleton |
| `IDialogService` | `DialogService` | Singleton |
| `INavigationService` | `ShellNavigationService` | Singleton |
| `IThemeService` | `ThemeService` | Singleton |
| `PendingStatus` | (очередь из одного сообщения) | Singleton |
| ViewModel / Страницы | — | Transient |

## 3. Структуры данных

Таблица `Habits` в файле `habits.db3` (`FileSystem.AppDataDirectory`). Инициализация — ленивая и потокобезопасная через `SemaphoreSlim`.

| Поле | Тип | Назначение |
|---|---|---|
| Id | int | PK, автоинкремент |
| Name | string | 3–50, уникально без учёта регистра |
| Description | string | ≤ 200 |
| IconKey | string | ключ из `HabitIcons` (в БД — ключ, не эмодзи) |
| ColorKey | string | ключ из `HabitColors` (в БД — ключ, не HEX) |
| GoalDays | int | одно из {7, 14, 21, 30, 66, 100} |
| CurrentStreak | int | сохранённая серия (не обнуляется при пропуске) |
| BestStreak | int | лучшая серия за всё время |
| LastCompletedDate | DateTime? | дата последней отметки (без времени) |
| CreatedAt | DateTime | из `IClock` |

## 4. Бизнес-правила

### 4.1. Отметка «выполнено сегодня» (R1–R7)

- «Вчера» = календарно (`today.AddDays(-1)`), а не `±24 ч` — корректно на границах месяца/года и при переходе на летнее время.
- Повторная отметка в тот же день — `AlreadyDoneToday` (не ошибка).
- `GoalReached` возвращается ровно в день, когда `CurrentStreak == GoalDays`.
- Дата устройства раньше `LastCompletedDate` → `HabitException(ClockMovedBack)`, данные не меняются.

### 4.2. Эффективная серия

В БД `CurrentStreak` не обнуляется (приложение может не запускаться несколько дней). При показе вычисляется `EffectiveStreak`:
- `last == today` или `last == today − 1` → `CurrentStreak`;
- иначе `0` и `IsStreakBroken = true`.

### 4.3. Контрольные сценарии (все 12 из ТЗ 6.5 покрыты тестами)

S1–S12 + E1–E5 — см. `HabitRulesTests.cs` в репозитории.

## 5. Экраны

| № | Экран | Файлы |
|---|---|---|
| 1 | Привычки (главная) | `HabitsPage`, `HabitsViewModel` |
| 2 | Статистика | `StatisticsPage`, `StatisticsViewModel` |
| 3 | Новая привычка | `AddHabitPage`, `AddHabitViewModel` |
| 4 | Настройки (по варианту) | `SettingsPage`, `SettingsViewModel` |

## 6. Навигация

`AppShell` с `TabBar` (Привычки / Статистика / Настройки), маршрут `add-habit` регистрируется в `AppShell.xaml.cs`. Переходы вызываются из ViewModel через `INavigationService` — ViewModel не знает о `Shell`. Системная кнопка «Назад» на форме перехватывается `Shell.BackButtonBehavior`.

## 7. Ошибки и уведомления

Каталог N01–N16 в одном файле `Notifications.cs`. ViewModel преобразует `HabitException.Kind` в канал (inline / баннер / строка состояния / диалог) согласно матрице 10.2 ТЗ. `ex.Message` пользователю не показывается. Технические исключения SQLite оборачиваются в `HabitException(Storage)` на границе репозитория.

## 8. Тестирование и автоматизация

| Показатель | Значение |
|---|---|
| Количество тестов | 77 (≥ 40 по ТЗ) |
| Время выполнения | ~1.7 с |
| Покрытие строк `HabitTracker.Core` | **94.78 %** (порог 80 %) |
| Покрытие ветвей | 94.23 % |

**Автоматизация:**
- Цель MSBuild `RunCoreTests` в проекте приложения запускает тесты при каждой сборке; флаг `SkipTests=true` отключает (требование 11.3).
- `coverlet.msbuild` с `Threshold=80`, `ThresholdType=line`, `Include=[HabitTracker.Core]*`.
- Git-хук `.githooks/pre-push` — локальный прогон тестов перед push.
- GitHub Actions `.github/workflows/tests.yml` — сборка Core+тестов, HTML-отчёт покрытия как артефакт.

Скриншоты: fig12 (покрытие), fig13 (успешный прогон CI).

## 9. Функция по варианту — экран «Настройки»

Экран с переключателем темы (Системная / Светлая / Тёмная) и версией приложения. Служба `ThemeService` применяет `Application.Current.UserAppTheme` и сохраняет выбор в `Preferences` под ключом `app_theme`. При запуске `App.OnStart` вызывает `ApplySaved()` — тема восстанавливается между запусками. Смена темы мгновенно перекрашивает все экраны благодаря `AppThemeBinding` в ресурсах.

## 10. Проблемы и способы их решения

1. **Фантомные «Cannot resolve symbol» в Rider после установки NuGet.** Сборка зелёная, но панель Problems красная — рассинхрон дизайн-тайм анализатора. Лечится `File → Invalidate Caches → Invalidate and Restart`.
2. **MSIX-ошибка `CustomBeforeMicrosoftCommonTargets` при сборке Windows.** Рассогласование версий Windows App SDK после смены графа пакетов. Полный очисткой `bin/obj` + перезапуск IDE — сборка восстанавливается.
3. **`SQLitePCL.Batteries_V2` стал internal в sqlite-net-pcl 1.11.285.** Класс больше недоступен пользователю, но пакет сам инициализирует провайдер — достаточно просто создавать соединение и `CreateTableAsync`.
4. **`Application.MainPage` устарел в .NET MAUI 10 (CS0618).** Заменил на переопределение `Application.CreateWindow`, возвращающее `new Window(new AppShell())` — современный API.

## 11. Вывод

Реализовано всё, что требуется ТЗ: три проекта с чистой `Core`, SQLite с ленивой потокобезопасной инициализацией, полный каталог уведомлений, правила серии с эффективной серией, 77 тестов с покрытием 94.78 %, автозапуск тестов при сборке, pre-push и CI, тёмная тема, функция по варианту.



---

