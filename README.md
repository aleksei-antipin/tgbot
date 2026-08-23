# TgBot — Telegram-бот с локальной LLM

## Метрики эксперимента

| Метрика | Значение |
|---|---|
| Размер спецификации в токенах | 2024 ¹ |
| Запустился ли с первого раза | — (ожидает живой проверки) |
| Количество вспомогательных запросов | 7 ² |
| Общее количество промптов | 5 ³ |
| Итоговое количество багов | — (ожидает живой проверки) ⁴ |
| Общее количество потраченных токенов | — (оценка по завершении) ⁵ |

¹ [SPEC.md](SPEC.md), честный подсчёт токенизатором `o200k_base` (tiktoken), 6907 символов.
² Обращения к внешним источникам информации: Context7 (документация Microsoft Agent Framework ×3, Telegram.Bot ×2), GitHub (официальный сэмпл Agent_With_Ollama), NuGet API (батч-проверка версий пакетов — 1 запрос).
³ Сообщения пользователя в сессии Claude Code до этапа реализации включительно.
⁴ Считаются функциональные дефекты, потребовавшие правок после первой сборки/запуска. Отдельно: 2 предупреждения первой сборки (конфликт версий OpenAI SDK, устаревший анализатор OllamaSharp) исправлены до нуля — как баги не считаются, если не проявились в работе.
⁵ Точный расход виден только в биллинге Anthropic; здесь — оценка по счётчику остатка бюджета сессии.

## Что это

Консольный Telegram-бот на .NET 10: принимает текстовое сообщение, отправляет
его в LLM через [Microsoft Agent Framework](https://github.com/microsoft/agent-framework)
и возвращает ответ в чат. LLM работает локально (Ollama), провайдер подменяется
настройкой без изменения кода. Полная спецификация — в [SPEC.md](SPEC.md).

Стек: `Telegram.Bot` (long polling) · `Microsoft.Agents.AI` · `OllamaSharp` /
`OpenAI` SDK · `DotNetEnv`.

## Быстрый старт

1. **Токен бота** — напишите [@BotFather](https://t.me/BotFather) в Telegram:
   `/newbot`, следуйте инструкциям, получите токен.

2. **Локальная LLM** (Ollama):

   ```bash
   brew install ollama
   brew services start ollama
   ollama pull qwen3:8b
   ```

3. **Настройки** — скопируйте шаблон и заполните:

   ```bash
   cp .env.example .env
   ```

   Впишите токен в `TELEGRAM_BOT_TOKEN`. Файл `.env` в git не попадает.

4. **Запуск**:

   ```bash
   dotnet run
   ```

   В консоли появится `Бот @имя запущен...` — пишите боту в Telegram.

## Смена LLM-провайдера

Провайдер и модель задаются в `.env`, код менять не нужно.

| Переменная | Назначение |
|---|---|
| `LLM_PROVIDER` | `ollama` — нативный протокол Ollama; `openai` — любой OpenAI-совместимый сервер |
| `LLM_MODEL` | имя модели у провайдера |
| `LLM_ENDPOINT` | адрес сервера; для `openai` пусто = api.openai.com |
| `LLM_API_KEY` | только для серверов с авторизацией |

Примеры:

```dotenv
# Ollama (по умолчанию)
LLM_PROVIDER=ollama
LLM_MODEL=qwen3:8b
LLM_ENDPOINT=http://localhost:11434
```

```dotenv
# LM Studio (или llama.cpp server, vLLM, OpenRouter, OpenAI)
LLM_PROVIDER=openai
LLM_MODEL=qwen/qwen3-8b
LLM_ENDPOINT=http://localhost:1234/v1
LLM_API_KEY=
```

Системные переменные окружения имеют приоритет над `.env`.

## Структура проекта

| Файл | Ответственность |
|---|---|
| [Program.cs](Program.cs) | точка входа: загрузка `.env`, polling-цикл, обработка сообщений |
| [BotConfig.cs](BotConfig.cs) | чтение и валидация настроек из окружения |
| [AgentFactory.cs](AgentFactory.cs) | создание `AIAgent` по выбранному провайдеру |
| [SPEC.md](SPEC.md) | спецификация проекта |
