using System.Net.Http.Json;
public class RagFlowClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _cfg;
    public RagFlowClient(HttpClient http, IConfiguration cfg) { _http = http; _cfg = cfg; }
    private string BaseUrl => _cfg.GetValue<string>("RagFlow:BaseUrl");

    public async Task<(string schemaInfo, string businessKnowledge)> GetAgentKnowledgeAsync(long agentId)
    {
        var resp = await _http.GetFromJsonAsync<AgentKnowledge>($"{BaseUrl}/agents/{agentId}/schema-summary");
        return (resp.SchemaInfo ?? "", resp.BusinessKnowledge ?? "");
    }

    private record AgentKnowledge(string SchemaInfo, string BusinessKnowledge);
}
