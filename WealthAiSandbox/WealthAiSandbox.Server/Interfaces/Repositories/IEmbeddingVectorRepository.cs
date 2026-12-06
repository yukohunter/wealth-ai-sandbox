using WealthAiSandbox.Server.Models.IntentRouting;

namespace WealthAiSandbox.Server.Interfaces.Repositories
{
    public interface IEmbeddingVectorRepository
    {
        Task<IEnumerable<PendingItemEmbedding>> GetItemsForStartupVectorPopulationAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<IntentVectorItem>> GetAllEmbeddedAsync(CancellationToken cancellationToken = default);
        Task UpdateItemsEmbeddingVectorsAsync(List<VectorRetrievalResultItem> vectors, CancellationToken cancellationToken = default);
    }
}
