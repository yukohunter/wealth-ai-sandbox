using System.Text.RegularExpressions;
using WealthAiSandbox.Server.Interfaces.Services;
using WealthAiSandbox.Server.Models.IntentRouting;

namespace WealthAiSandbox.Server.Services
{
    public partial class IntentRouterService(IEmbeddingVectorService embeddingVectorService,
        IFreeTextParseService freeTextParseService,
        ILogger<IntentRouterService> logger) : IIntentRouterService
    {
        private const string FallbackUrl = "/not-found";

        // Whole phrase match for one of the words/phrase without backtracking
        [GeneratedRegex(@"\b(?:where|how|navigate|take me)\b", RegexOptions.IgnoreCase)]
        private static partial Regex NavigationRegex();

        private static bool MatchesWholeNavigationPhrase(string input) => NavigationRegex().IsMatch(input);

        // Whole word match
        [GeneratedRegex(@"\bfilter\b", RegexOptions.IgnoreCase)]
        private static partial Regex FilterRegex();

        private static bool MatchesWholeFilterPhrase(string input) => FilterRegex().IsMatch(input);

        public async Task<IntentRouterResult> RouteUserIntentAsync(string freeText, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("User input: {freeText}", freeText);

            // Fast-path 1: Explicit filter keyword (no embedding API call needed)
            if (MatchesWholeFilterPhrase(freeText))
            {
                var filter = await freeTextParseService.GetAssignmentFilterByFreeTextAsync(freeText, cancellationToken);
                return new IntentRouterResult { RouteType = "Filter", AssignmentFilter = filter };
            }

            var userVector = await embeddingVectorService.GetEmbeddingVectorAsync(freeText, cancellationToken);
            if (userVector is null)
            {
                return CreateFallbackResult();
            }

            var items = await embeddingVectorService.GetAllVectorItemsAsync(cancellationToken);

            // Fast-path 2: Explicit navigation keyword
            if (MatchesWholeNavigationPhrase(freeText))
            {
                return ResolveNavigationRoute(items, userVector);
            }

            // Semantic Stage 1: Classify intent against sample phrases
            var samples = items.Where(i => i.IsSample);
            var bestSample = embeddingVectorService.FindBestMatch(samples, userVector);

            if (bestSample is null)
            {
                return CreateFallbackResult();
            }

            // Semantic Stage 2: Execute matched intent
            if (bestSample.TypeId == (int)EmbeddingItemType.NavigationLink)
            {
                return ResolveNavigationRoute(items, userVector);
            }

            var parsedFilter = await freeTextParseService.GetAssignmentFilterByFreeTextAsync(freeText, cancellationToken);
            return new IntentRouterResult { RouteType = "Filter", AssignmentFilter = parsedFilter };
        }

        private IntentRouterResult ResolveNavigationRoute(IEnumerable<IntentVectorItem> items, float[] userVector)
        {
            var candidates = items.Where(i => !i.IsSample && i.TypeId == (int)EmbeddingItemType.NavigationLink);
            var bestMatchLink = embeddingVectorService.FindBestMatch(candidates, userVector);
            return bestMatchLink?.TargetUrl is null ?
                        CreateFallbackResult() :
                        new IntentRouterResult { RouteType = "Navigation", TargetUrl = bestMatchLink.TargetUrl };
        }

        private static IntentRouterResult CreateFallbackResult()
        {
            return new() { RouteType = "Navigation", TargetUrl = FallbackUrl };
        }
    }
}
