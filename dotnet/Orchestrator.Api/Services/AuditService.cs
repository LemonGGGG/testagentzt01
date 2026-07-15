public class AuditService
{
    public Task LogAsync(long agentId, string sessionId, string query, PlannerResult plan)
    {
        // TODO: persist to database or logging system (timestamp, tokens, agentId, sessionId, plan)
        Console.WriteLine($"AUDIT: agent={agentId} session={sessionId} query={query}");
        return Task.CompletedTask;
    }
}
