using WealthAiSandbox.Server.Models.IntentRouting;

namespace WealthAiSandbox.Server.Interfaces.Services
{
    public interface IEmbeddingVectorService
    {
        Task<List<VectorRetrievalResultItem>> GetEmbeddingVectorsAsync(IEnumerable<VectorRetrievalRequestItem> requestItems,
            CancellationToken cancellationToken = default);

        Task<float[]?> GetEmbeddingVectorAsync(string freeText, CancellationToken cancellationToken = default);
        IntentVectorItem? FindBestMatch(IEnumerable<IntentVectorItem> items, float[] userVector, float? minimumScore = null);
        Task PopulateMissingVectorsAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyList<IntentVectorItem>> GetAllVectorItemsAsync(CancellationToken cancellationToken = default);
    }
}
