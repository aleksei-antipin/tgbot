using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using TgBot;

// .env дополняет окружение; уже заданные системные переменные имеют приоритет.
DotNetEnv.Env.TraversePath().NoClobber().Load();

BotConfig config;
try
{
    config = BotConfig.Load();
}
catch (InvalidOperationException ex)
{
    Console.Error.WriteLine($"Ошибка конфигурации: {ex.Message}");
    return 1;
}

var agent = AgentFactory.Create(config);

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

var bot = new TelegramBotClient(config.TelegramBotToken, cancellationToken: cts.Token);
var me = await bot.GetMe();

bot.OnError += (exception, source) =>
{
    Console.Error.WriteLine($"[{source}] {exception}");
    return Task.CompletedTask;
};

bot.OnMessage += async (message, _) =>
{
    if (message.Text is not { } text)
    {
        await bot.SendMessage(message.Chat, "Я понимаю только текстовые сообщения.");
        return;
    }

    try
    {
        await bot.SendChatAction(message.Chat, ChatAction.Typing);
        var response = await agent.RunAsync(text, cancellationToken: cts.Token);
        await SendInChunks(message.Chat.Id, response.Text);
    }
    catch (OperationCanceledException) when (cts.IsCancellationRequested)
    {
        // Остановка бота — молча выходим.
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Ошибка вызова LLM: {ex}");
        await bot.SendMessage(message.Chat, "Произошла ошибка при обращении к модели, попробуйте ещё раз.");
    }
};

Console.WriteLine($"Бот @{me.Username} запущен. Провайдер: {config.LlmProvider}, модель: {config.LlmModel}.");
Console.WriteLine("Ctrl+C — остановка.");

try
{
    await Task.Delay(Timeout.Infinite, cts.Token);
}
catch (OperationCanceledException)
{
}

Console.WriteLine("Бот остановлен.");
return 0;

// Telegram ограничивает сообщение 4096 символами — длинные ответы режем на части.
async Task SendInChunks(long chatId, string text)
{
    const int limit = 4096;
    if (string.IsNullOrWhiteSpace(text))
    {
        await bot.SendMessage(chatId, "Модель вернула пустой ответ.");
        return;
    }

    for (var offset = 0; offset < text.Length; offset += limit)
    {
        await bot.SendMessage(chatId, text.Substring(offset, Math.Min(limit, text.Length - offset)));
    }
}
