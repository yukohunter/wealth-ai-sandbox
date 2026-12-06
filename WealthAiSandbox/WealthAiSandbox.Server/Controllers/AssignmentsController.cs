using Microsoft.AspNetCore.Mvc;
using WealthAiSandbox.Server.Interfaces.Repositories;
using WealthAiSandbox.Server.Models.Assignments;

namespace WealthAiSandbox.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AssignmentsController(IAssignmentRepository assignmentRepository) : ControllerBase
    {
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetAssignments(
            [FromQuery] AssignmentFilter? filter,
            CancellationToken cancellationToken)
        {
            filter ??= new AssignmentFilter();

            var assignments = await assignmentRepository.GetAssignmentsAsync(filter, cancellationToken);
            return Ok(assignments);
        }
    }
}
