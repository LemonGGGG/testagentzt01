using System.Text.Json;
using Microsoft.AspNetCore.SignalR;

public class OrchestrationService
{
    private readonly DifyClient _dify;
    private readonly RagFlowClient _rag;
    private readonly DbConfigProvider _db;
    private readonly SqlExecutor _sql;
    private readonly IHubContext<StreamHub> _hub;
    private readonly AuditService _audit;

    public OrchestrationService(DifyClient dify, RagFlowClient rag, DbConfigProvider db, SqlExecutor sql,
                                IHubContext<StreamHub> hub, AuditService audit)
    {
        _dify = dify; _rag = rag; _db = db; _sql = sql; _hub = hub; _audit = audit;
    }

    // Start the end-to-end process (fire-and-forget)
    public async Task StartQuery(long agentId, string query, string sessionId, QueryOptions options)
    {
        try
        {
            // 1. fetch schema & business knowledge
            var (schema, bk) = await _rag.GetAgentKnowledgeAsync(agentId);

            // 2. planner
            var plannerPayload = new { SchemaInfo = schema, BusinessKnowledge = bk, Query = query };
            var plannerJson = await _dify.CallPlannerAsync(plannerPayload);
            var plan = JsonSerializer.Deserialize<PlannerResult>(plannerJson);

            // push plan to clients
            await _hub.Clients.Group(sessionId).SendAsync("ReceivePlan", plan);

            if (options.HumanFeedback)
            {
                // wait for feedback (simple loop polling; production should use proper signal/resume)
                // For this scaffold, we just return and expect the frontend to call /feedback to resume.
                return;
            }

            // iterate steps
            var collectedData = new List<object>();
            foreach (var step in plan.ExecutionPlan)
            {
                if (step.ToolToUse == "sql_generate")
                {
                    var sqlPayload = new { SchemaInfo = schema, BusinessKnowledge = bk, ExecutionDescription = step.ToolParameters.Instruction, DB_DIALECT = "mysql" };
                    var sqlResp = await _dify.CallSqlGenAsync(sqlPayload);
                    var sqlText = ExtractSql(sqlResp);
                    await _hub.Clients.Group(sessionId).SendAsync("ReceiveSql", sqlText);

                    // semantic check
                    var semPayload = new { SchemaInfo = schema, BusinessKnowledge = bk, Query = query, Sql = sqlText };
                    var semResp = await _dify.CallSemanticCheckAsync(semPayload);
                    // if semantic check says "不通过" -> send suggestion and stop (backend can escalate to human)
                    if (semResp.TrimStart().StartsWith("不通过"))
                    {
                        await _hub.Clients.Group(sessionId).SendAsync("ReceiveExecutionResult", new { error = semResp });
                        return;
                    }

                    // execute SQL
                    var connStr = _db.GetConnectionStringForAgent(agentId);
                    var execResult = await _sql.ExecuteAsync(connStr, sqlText);
                    await _hub.Clients.Group(sessionId).SendAsync("ReceiveExecutionResult", execResult);
                    collectedData.Add(new { step = step.Step, sql = sqlText, result = execResult });
                }
                else if (step.ToolToUse == "python_analyze")
                {
                    // left as extension point: call python executor
                }
                else if (step.ToolToUse == "report_generate")
                {
                    var reportPayload = new { Plan = plan, Data = collectedData, BusinessKnowledge = bk };
                    var report = await _dify.CallReportAsync(reportPayload);
                    await _hub.Clients.Group(sessionId).SendAsync("ReceiveReport", report);
                }
            }

            // audit
            await _audit.LogAsync(agentId, sessionId, query, plan);
        }
        catch (Exception ex)
        {
            await _hub.Clients.Group(sessionId).SendAsync("ReceiveError", ex.Message);
        }
    }

    private string ExtractSql(string resp)
    {
        // naive extraction of ---SQL_START--- ... ---SQL_END---
        var start = resp.IndexOf("---SQL_START---");
        var end = resp.IndexOf("---SQL_END---");
        if (start >= 0 && end > start)
        {
            return resp.Substring(start + "---SQL_START---".Length, end - (start + "---SQL_START---".Length)).Trim();
        }
        return resp.Trim(); // fallback
    }

    public void HandleFeedback(string sessionId, bool approved, string content)
    {
        // TODO: implement resume logic (restore session state and continue)
        // For scaffold: just log; production must resume the paused orchestration
    }
}
