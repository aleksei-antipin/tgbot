using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;

namespace TgBot;

public static class AgentFactory
{
    private const string AgentName = "TgBot";

    private const string Instructions =
        "Ты — полезный ассистент в Telegram. Отвечай кратко и по делу на языке собеседника.";

    public static AIAgent Create(BotConfig config) => config.LlmProvider switch
    {
        LlmProvider.Ollama => CreateOllama(config),
        LlmProvider.OpenAi => CreateOpenAi(config),
        _ => throw new ArgumentOutOfRangeException(nameof(config), config.LlmProvider, null),
    };

    private static AIAgent CreateOllama(BotConfig config) =>
        new OllamaApiClient(new Uri(config.LlmEndpoint!), config.LlmModel)
            .AsAIAgent(instructions: Instructions, name: AgentName);

    private static AIAgent CreateOpenAi(BotConfig config)
    {
        var options = new OpenAIClientOptions();
        if (config.LlmEndpoint is not null)
        {
            options.Endpoint = new Uri(config.LlmEndpoint);
        }

        // Локальные OpenAI-совместимые серверы (LM Studio, llama.cpp) не проверяют ключ,
        // но SDK требует непустое значение.
        var credential = new ApiKeyCredential(config.LlmApiKey ?? "not-needed");

        return new OpenAIClient(credential, options)
            .GetChatClient(config.LlmModel)
            .AsIChatClient()
            .AsAIAgent(instructions: Instructions, name: AgentName);
    }
}
