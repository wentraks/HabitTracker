# HabitTracker — трекер привычек

Итоговая самостоятельная практическая работа по дисциплине
«Разработка мобильных приложений».

Приложение для отслеживания ежедневных привычек: серии дней подряд,
прогресс до цели, статистика. Данные хранятся локально (SQLite).
Функция по варианту: экран «Настройки» (тема с сохранением в Preferences, версия).

## Состав решения

| Проект | Назначение |
|---|---|
| `HabitTracker` | MAUI-приложение: страницы XAML, ViewModel, SQLite-репозиторий, службы |
| `HabitTracker.Core` | Модели, бизнес-правила, сервис, интерфейсы. Без зависимостей от MAUI |
| `HabitTracker.Tests` | Тесты xUnit для `HabitTracker.Core` (77 тестов) |

## Сборка и запуск

Открыть `HabitTracker.sln` в JetBrains Rider, выбрать целевую платформу
(Windows Machine или Android-эмулятор) и запустить проект `HabitTracker`.
При сборке приложения автоматически прогоняются тесты Core (цель MSBuild
`RunCoreTests`); отключить: сборка с свойством `SkipTests=true`.

## Тесты и покрытие

В Rider: правый клик по `HabitTracker.Tests` → Run Unit Tests (77 тестов, ~1 c).
Покрытие строк `HabitTracker.Core` — 94.78 % (порог coverlet.msbuild: 80 %, line, total).
HTML-отчёт покрытия сохраняется как артефакт `coverage-report` в GitHub Actions.

## Автоматизация

- Цель MSBuild `RunCoreTests` в проекте приложения (флаг `SkipTests`).
- Git-хук `.githooks/pre-push`: прогон тестов перед отправкой
  (включён локально: `git config core.hooksPath .githooks`).
- CI: `.github/workflows/tests.yml` — сборка Core+тестов, покрытие, артефакты.

## Отчёт и скриншоты

Отчёт: `docs/report.md`. Скриншоты: `docs/images/fig1.png … fig13.png`.