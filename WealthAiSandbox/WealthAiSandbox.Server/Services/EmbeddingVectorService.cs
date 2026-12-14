using Microsoft.Extensions.Caching.Memory;
using OllamaSharp;
using OllamaSharp.Models;
using System.Numerics.Tensors;
using System.Runtime.InteropServices;
using WealthAiSandbox.Server.Interfaces.Repositories;
using WealthAiSandbox.Server.Interfaces.Services;
using WealthAiSandbox.Server.Models.IntentRouting;

namespace WealthAiSandbox.Server.Services
{
    public partial class EmbeddingVectorService(IHttpClientFactory httpClientFactory,
        IEmbeddingVectorRepository embeddingVectorRepository,
        IMemoryCache memoryCache,
        ILogger<EmbeddingVectorService> logger) : IEmbeddingVectorService
    {
        private const string DefaultOllamaEmbeddingModel = "mxbai-embed-large";
        private const float DefaultMinimumSimilarityScore = 0.55f;
        private const string VectorCacheKey = "IntentVectorItems";

        public async Task<List<VectorRetrievalResultItem>> GetEmbeddingVectorsAsync(
            IEnumerable<VectorRetrievalRequestItem> requestItems,
            CancellationToken cancellationToken = default)
        {
            var requestItemList = requestItems.ToList();
            if (requestItemList.Count == 0)
            {
                return [];
            }

            var input = requestItemList.Select(l => l.Text).ToList();
            var response = await CallApiForEmbeddingAsync(input, cancellationToken);

            if (response?.Embeddings is null || response.Embeddings.Count != requestItemList.Count)
            {
                logger.LogError(
                   "Embedding count mismatch: sent {ExpectedCount} items to Ollama, but received {ActualCount}.",
                   requestItemList.Count, response?.Embeddings?.Count ?? 0);
                return [];
            }

            var results = new List<VectorRetrievalResultItem>(requestItemList.Count);

            for (int i = 0; i < requestItemList.Count; i++)
            {
                float[] embedding = response.Embeddings[i];
                NormalizeInPlace(embedding);

                var item = new VectorRetrievalResultItem
                {
                    Id = requestItemList[i].Id,
                    VectorBinary = ConvertFloatArrayToBytes(embedding)
                };
                results.Add(item);
            }

            return results;
        }

        public async Task<float[]?> GetEmbeddingVectorAsync(string freeText, CancellationToken cancellationToken = default)
        {
            var response = await CallApiForEmbeddingAsync([freeText], cancellationToken);

            if (response?.Embeddings is null || response.Embeddings.Count == 0)
            {
                return null;
            }

            float[] embedding = response.Embeddings[0];
            NormalizeInPlace(embedding);
            return embedding;
        }

        private async Task<EmbedResponse?> CallApiForEmbeddingAsync(List<string> input, CancellationToken cancellationToken)
        {
            var httpClient = httpClientFactory.CreateClient("OllamaClient");
            var ollamaClient = new OllamaApiClient(httpClient, defaultModel: DefaultOllamaEmbeddingModel);

            var request = new EmbedRequest
            {
                Input = input
            };

            try
            {
                return await ollamaClient.EmbedAsync(request, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Ollama API call for getting embedding vector(s) failed.");
                return null;
            }
        }

        public IntentVectorItem? FindBestMatch(IEnumerable<IntentVectorItem> items, float[] userVector, float? minimumScore = null)
        {
            IntentVectorItem? bestMatch = null;
            float highestScore = minimumScore ?? DefaultMinimumSimilarityScore;
            ReadOnlySpan<float> userSpan = userVector.AsSpan();

            foreach (var item in items)
            {
                if (item.VectorBinary is null || item.VectorBinary.Length == 0)
                {
                    continue;
                }

                ReadOnlySpan<float> itemSpan = CastBytesToFloatSpan(item.VectorBinary);
                float score = TensorPrimitives.Dot(userSpan, itemSpan);

                if (score > highestScore)
                {
                    highestScore = score;
                    bestMatch = item;
                }
                LogSimilarityScore(logger, score, item.Text, item.TargetUrl);
            }

            return bestMatch;
        }

        public async Task PopulateMissingVectorsAsync(CancellationToken cancellationToken = default)
        {
            var items = await embeddingVectorRepository.GetItemsForStartupVectorPopulationAsync(cancellationToken);
            var pendingList = items?.ToList();

            if (pendingList is null || pendingList.Count == 0)
            {
                return;
            }

            var generalizedItems = pendingList.Select(i => new VectorRetrievalRequestItem
            {
                Id = i.Id,
                Text = string.IsNullOrWhiteSpace(i.Description)
                   ? i.Text
                   : $"{i.Text} - {i.Description}"
            });

            var results = await GetEmbeddingVectorsAsync(generalizedItems, cancellationToken);

            if (results.Count > 0)
            {
                await embeddingVectorRepository.UpdateItemsEmbeddingVectorsAsync(results, cancellationToken);
                memoryCache.Remove(VectorCacheKey);
            }
        }

        public async Task<IReadOnlyList<IntentVectorItem>> GetAllVectorItemsAsync(CancellationToken cancellationToken = default)
        {
            if (memoryCache.TryGetValue(VectorCacheKey, out IReadOnlyList<IntentVectorItem>? cachedItems)
                && cachedItems is not null)
            {
                return cachedItems;
            }

            var items = await embeddingVectorRepository.GetAllEmbeddedAsync(cancellationToken);
            var list = items.ToList();

            if (list.Count > 0)
            {
                memoryCache.Set(VectorCacheKey, list);
            }

            return list;
        }

        private static byte[] ConvertFloatArrayToBytes(float[] floatArr)
        {
            return MemoryMarshal.AsBytes(floatArr.AsSpan()).ToArray();
        }

        private static ReadOnlySpan<float> CastBytesToFloatSpan(byte[] byteArr)
        {
            return MemoryMarshal.Cast<byte, float>(byteArr.AsSpan());
        }

        private static void NormalizeInPlace(Span<float> vector)
        {
            float norm = TensorPrimitives.Norm(vector);
            if (norm > 0f)
            {
                TensorPrimitives.Divide(vector, norm, vector);
            }
        }

        [LoggerMessage(Level = LogLevel.Debug, Message = "score: {Score}, text: {Text}, url: {TargetUrl}")]
        private static partial void LogSimilarityScore(ILogger logger, float score, string? text, string? targetUrl);
    }
}
