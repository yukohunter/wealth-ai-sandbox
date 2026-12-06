using WealthAiSandbox.Server.Models.Assignments;

namespace WealthAiSandbox.Server.Interfaces.Services
{
    public interface IFreeTextParseService
    {
        Task<AssignmentFilter> GetAssignmentFilterByFreeTextAsync(string freeText, CancellationToken cancellationToken = default);
        Task WarmUpModelAsync(CancellationToken cancellationToken = default);
    }
}
