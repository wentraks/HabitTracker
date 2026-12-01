# HabitTracker — трекер привычек

Итоговая самостоятельная практическая работа.

Приложение для отслеживания ежедневных привычек: серии дней подряд,
прогресс до цели, статистика. Данные хранятся локально (SQLite).

## Состав решения

| Проект | Назначение |
|---|---|
| `HabitTracker` | MAUI-приложение: страницы XAML, ViewModel, SQLite-репозиторий, службы |
| `HabitTracker.Core` | Модели, бизнес-правила, сервис, интерфейсы. Без зависимостей от MAUI |
| `HabitTracker.Tests` | Тесты xUnit для `HabitTracker.Core` |

## Сборка и запуск

Открыть `HabitTracker.sln` в JetBrains Rider, выбрать целевую платформу
(Android-эмулятор/устройство или Windows Machine) и запустить проект `HabitTracker`.

## Тесты

В Rider: правый клик по проекту `HabitTracker.Tests` → Run Unit Tests.