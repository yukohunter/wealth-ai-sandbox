using OllamaSharp;
using OllamaSharp.Models;
using OllamaSharp.Models.Chat;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using WealthAiSandbox.Server.Interfaces.Services;
using WealthAiSandbox.Server.Models.Assignments;

namespace WealthAiSandbox.Server.Services
{
    public class FreeTextParseService(IHttpClientFactory httpClientFactory, ILogger<FreeTextParseService> logger,
        IJsonSerializer jsonSerializer)
        : IFreeTextParseService
    {
        private const string DefaultOllamaJsonExtractionModel = "qwen2.5:1.5b";

        private const string SystemPrompt = """
           You are an AI assistant that extracts search and filter parameters from free-text user requests.
           Analyze the user input and extract values for these specific keys: "custodian", "type", "program", "strategy", "accountName", "portfolioName", and "monitorStatus".
           If a parameter is not mentioned, set its value to null.
           If the user just mentioned status, map it to monitorStatus.
           If the user mentioned error status, set the monitorStatus value to "errored".
           If the user mentioned XXX portfolio, set the portfolioName value only to that, not the accountName, nor the program.
           If the user mentioned XXX strategy, set the strategy value only to that, not the portfolioName, nor the program.
           Do NOT use a hyphen between words.
           Do NOT include "account" in the accountName value.
           Do NOT include "portfolio" in the portfolioName value.
           Example: 'custodian schwab with strategy Test' -> { "custodian": "Schwab", "strategy": "Test" }
           Example: 'error status' -> { "monitorStatus": "errored" }
           Example: 'tax-advantage program' -> { "program": "tax advantage" }
        """;

        private static readonly JsonNode FilterSchema = JsonSchemaExporter.GetJsonSchemaAsNode(
           JsonSerializerOptions.Web,
           typeof(AssignmentFilter)
        );

        public async Task<AssignmentFilter> GetAssignmentFilterByFreeTextAsync(string freeText,
            CancellationToken cancellationToken = default)
        {
            var ollamaClient = CreateOllamaClient();

            var chatRequest = new ChatRequest
            {
                Messages =
                [
                    new Message{ Role = ChatRole.System, Content = SystemPrompt },
                    new Message{ Role = ChatRole.User, Content = freeText }
                ],
                Format = FilterSchema,
                Stream = false,
                Options = new RequestOptions
                {
                    Temperature = 0.0f,
                    NumCtx = 1024, // Prevent Ollama from allocating a large default context buffer
                    NumPredict = 120 // A safety guardrail so a runaway response would not stall the CPU
                }
            };

            string? jsonText;
            try
            {
                var response = await ollamaClient.ChatAsync(chatRequest, cancellationToken)
                               .FirstOrDefaultAsync(cancellationToken);
                jsonText = response?.Message?.Content;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Ollama API call failed with the free text: {freeText}", freeText);
                // Fall back to unfiltered results rather than breaking the search experience
                return new AssignmentFilter();
            }

            if (string.IsNullOrWhiteSpace(jsonText))
            {
                return new AssignmentFilter();
            }

            try
            {
                return jsonSerializer.Deserialize<AssignmentFilter>(jsonText) ?? new AssignmentFilter();
            }
            catch (Exception)
            {
                logger.LogWarning("Failed to parse Ollama response. Raw json: {jsonText}", jsonText);
                return new AssignmentFilter();
            }
        }

        public async Task WarmUpModelAsync(CancellationToken cancellationToken)
        {
            var ollamaClient = CreateOllamaClient();

            var warmUpRequest = new ChatRequest
            {
                Messages = [new Message { Role = ChatRole.User, Content = "ping" }],
                Stream = false,
                Options = new RequestOptions
                {
                    NumCtx = 1024,
                    NumPredict = 1, // Generate just 1 token to trigger model loading into memory
                }
            };

            try
            {
                await foreach (var _ in ollamaClient.ChatAsync(warmUpRequest, cancellationToken))
                {
                    break;
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Ollama chat model warm-up failed.");
            }
        }

        private OllamaApiClient CreateOllamaClient()
        {
            var httpClient = httpClientFactory.CreateClient("OllamaClient");
            return new OllamaApiClient(httpClient, defaultModel: DefaultOllamaJsonExtractionModel);
        }
    }
}
