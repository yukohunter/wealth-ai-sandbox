using Dapper;
using System.Data;
using WealthAiSandbox.Server.Interfaces.Repositories;
using WealthAiSandbox.Server.Models.IntentRouting;

namespace WealthAiSandbox.Server.Repositories
{
    public class EmbeddingVectorRepository(IDbConnectionFactory connectionFactory) : IEmbeddingVectorRepository
    {
        public async Task<IEnumerable<PendingItemEmbedding>> GetItemsForStartupVectorPopulationAsync(CancellationToken cancellationToken = default)
        {
            const string sql = """
               SELECT Id, Text, Description
               FROM dbo.ItemsWithEmbeddingVectors
               WHERE VectorBinary IS NULL;
            """;

            var command = new CommandDefinition(
               commandText: sql,
               cancellationToken: cancellationToken
            );

            using IDbConnection connection = connectionFactory.CreateConnection();
            return await connection.QueryAsync<PendingItemEmbedding>(command);
        }

        public async Task<IEnumerable<IntentVectorItem>> GetAllEmbeddedAsync(CancellationToken cancellationToken = default)
        {
            const string sql = """
               SELECT Id, IsSample, VectorBinary, TargetUrl, TypeId, Text
               FROM dbo.ItemsWithEmbeddingVectors
               WHERE VectorBinary IS NOT NULL;
            """;

            var command = new CommandDefinition(
               commandText: sql,
               cancellationToken: cancellationToken
            );

            using IDbConnection connection = connectionFactory.CreateConnection();
            return await connection.QueryAsync<IntentVectorItem>(command);
        }

        public async Task UpdateItemsEmbeddingVectorsAsync(List<VectorRetrievalResultItem> vectors,
            CancellationToken cancellationToken = default)
        {
            if (vectors is null || vectors.Count == 0)
            {
                return;
            }

            using IDbConnection connection = connectionFactory.CreateConnection();

            foreach (var batch in vectors.Chunk(500))
            {
                //Build a parameter list like (@Id0, @VectorBinary0), (@Id1, @VectorBinary1), ....
                var valueParams = string.Join(",\n", batch.Select((x, i) => $"(@Id{i}, @VectorBinary{i})"));

                var sql = $"""
                   UPDATE i
                   SET i.VectorBinary = v.VectorBinary
                   FROM dbo.ItemsWithEmbeddingVectors i
                   INNER JOIN (VALUES {valueParams}) AS v(Id, VectorBinary)
                   ON i.Id = v.Id
                """;

                var parameters = new DynamicParameters();
                for (int i = 0; i < batch.Length; i++)
                {
                    parameters.Add($"Id{i}", batch[i].Id);
                    parameters.Add($"VectorBinary{i}", batch[i].VectorBinary, DbType.Binary);
                }

                var command = new CommandDefinition(
                   commandText: sql,
                   parameters: parameters,
                   cancellationToken: cancellationToken
                );

                await connection.ExecuteAsync(command);
            }
        }
    }
}
