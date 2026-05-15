using Google.GenAI;
using ApiIA.Models;

namespace ApiIA.Services;

public class GeminiService
{
    private readonly Client _client;
    private readonly string _model;

    public GeminiService(IConfiguration config)
    {
        var apiKey = config["GoogleAI:ApiKey"]
                     ?? throw new InvalidOperationException("GoogleAI ApiKey no configurado.");

        _model = config["GoogleAI:Model"] ?? "gemini-3.1-flash-lite";

        _client = new Client(apiKey: apiKey);
    }

    public async Task<ChatResponse> SendMessageAsync(string message)
    {
        var response = await _client.Models.GenerateContentAsync(
            model: _model,
            contents: message
        );

        var promptTokens = response.UsageMetadata?.PromptTokenCount ?? 0;
        var responseTokens = response.UsageMetadata?.CandidatesTokenCount ?? 0;
        var totalTokens = response.UsageMetadata?.TotalTokenCount ?? 0;

        return new ChatResponse
        {
            Reply = response.Text ?? "Sin respuesta",
            PromptTokens = promptTokens,
            ResponseTokens = responseTokens,
            TotalTokens = totalTokens
        };
    }
}