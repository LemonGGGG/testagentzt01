using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/agents/{agentId}/feedback")]
public class FeedbackController : ControllerBase
{
    private readonly OrchestrationService _orch;
    public FeedbackController(OrchestrationService orch) { _orch = orch; }

    [HttpPost]
    public IActionResult Feedback(long agentId, [FromBody] FeedbackRequest req)
    {
        _orch.HandleFeedback(req.SessionId, req.Approved, req.FeedbackContent);
        return Ok();
    }
}

public record FeedbackRequest(string SessionId, bool Approved, string FeedbackContent);
