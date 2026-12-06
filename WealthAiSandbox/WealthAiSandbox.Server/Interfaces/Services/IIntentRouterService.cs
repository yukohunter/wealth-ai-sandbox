using WealthAiSandbox.Server.Models.IntentRouting;

namespace WealthAiSandbox.Server.Interfaces.Services
{
    public interface IIntentRouterService
    {
        Task<IntentRouterResult> RouteUserIntentAsync(string freeText, CancellationToken cancellationToken = default);
    }
}
