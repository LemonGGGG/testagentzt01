using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/agents/{agentId}/query")]
public class QueryController : ControllerBase
{
    private readonly OrchestrationService _orch;

    public QueryController(OrchestrationService orch)
    {
        _orch = orch;
    }

    [HttpPost]
    public IActionResult Start(long agentId, [FromBody] QueryRequest req)
    {
        var sessionId = Guid.NewGuid().ToString();
        // Fire-and-forget orchestration (background)
        _ = _orch.StartQuery(agentId, req.Query, sessionId, req.Options);
        return Ok(new { sessionId });
    }
}

public record QueryRequest(string Query, QueryOptions Options);
public record QueryOptions(bool HumanFeedback = false, bool Nl2SqlOnly = false);
