using Microsoft.AspNetCore.Mvc;
using WealthAiSandbox.Server.Interfaces.Services;
using WealthAiSandbox.Server.Models.IntentRouting;

namespace WealthAiSandbox.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class IntentRouterController(IIntentRouterService intentRouterService) : ControllerBase
    {
        [HttpPost("route")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IntentRouterResult>> Route([FromBody] IntentRouterRequest request,
            CancellationToken cancellationToken)
        {
            var route = await intentRouterService.RouteUserIntentAsync(request.FreeText, cancellationToken);
            return Ok(route);
        }
    }
}
