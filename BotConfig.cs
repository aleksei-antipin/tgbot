namespace TgBot;

public enum LlmProvider
{
    Ollama,
    OpenAi,
}

public sealed record BotConfig(
    string TelegramBotToken,
    LlmProvider LlmProvider,
    string LlmModel,
    string? LlmEndpoint,
    string? LlmApiKey)
{
    public static BotConfig Load()
    {
        var token = Require("TELEGRAM_BOT_TOKEN");

        var providerRaw = Require("LLM_PROVIDER");
        var provider = providerRaw.Trim().ToLowerInvariant() switch
        {
            "ollama" => LlmProvider.Ollama,
            "openai" => LlmProvider.OpenAi,
            _ => throw new InvalidOperationException(
                $"Неизвестный LLM_PROVIDER '{providerRaw}'. Допустимые значения: ollama, openai."),
        };

        var model = Require("LLM_MODEL");
        var endpoint = Optional("LLM_ENDPOINT");

        if (provider == LlmProvider.Ollama && endpoint is null)
        {
            throw new InvalidOperationException(
                "LLM_ENDPOINT обязателен для провайдера ollama (например http://localhost:11434).");
        }

        return new BotConfig(token, provider, model, endpoint, Optional("LLM_API_KEY"));
    }

    private static string Require(string name) =>
        Optional(name) ?? throw new InvalidOperationException(
            $"Переменная окружения {name} не задана. Заполните .env (см. .env.example).");

    private static string? Optional(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
