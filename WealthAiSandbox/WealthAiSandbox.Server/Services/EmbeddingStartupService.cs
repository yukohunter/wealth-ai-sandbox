using WealthAiSandbox.Server.Interfaces.Services;

namespace WealthAiSandbox.Server.Services
{
    public class EmbeddingStartupService(IServiceScopeFactory scopeFactory, ILogger<EmbeddingStartupService> logger)
        : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var embeddingVectorService = scope.ServiceProvider.GetRequiredService<IEmbeddingVectorService>();
                var freeTextParseService = scope.ServiceProvider.GetRequiredService<IFreeTextParseService>();

                // 1. Populate any missing DB vectors (also warms up the embedding model if items were pending)
                await embeddingVectorService.PopulateMissingVectorsAsync(cancellationToken);

                // 2. Pre-load IMemoryCache and ensure the embedding model is warm in Ollama memory
                await embeddingVectorService.GetAllVectorItemsAsync(cancellationToken);
                await embeddingVectorService.GetEmbeddingVectorAsync("warmup", cancellationToken);

                // 3. Pre-load the extraction LLM into Ollama memory so the first user query is fast
                await freeTextParseService.WarmUpModelAsync(cancellationToken);

                logger.LogInformation("Background embedding cache and model warm-up completed.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "An error occurred while generating startup embeddings.");
            }
        }
    }
}
