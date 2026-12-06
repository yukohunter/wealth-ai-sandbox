using WealthAiSandbox.Server.Models.Assignments;

namespace WealthAiSandbox.Server.Interfaces.Repositories
{
    public interface IAssignmentRepository
    {
        Task<IEnumerable<AssignmentDto>> GetAssignmentsAsync(AssignmentFilter filter,
            CancellationToken cancellationToken = default);
    }
}
