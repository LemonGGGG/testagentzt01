using Microsoft.AspNetCore.SignalR;

public class StreamHub : Hub
{
    // client should join group named by sessionId
    public Task JoinSession(string sessionId) => Groups.AddToGroupAsync(Context.ConnectionId, sessionId);
    public Task LeaveSession(string sessionId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, sessionId);

    // helpers for server to send
    public async Task SendPlan(string sessionId, object plan) => await Clients.Group(sessionId).SendAsync("ReceivePlan", plan);
    public async Task SendSql(string sessionId, string sql) => await Clients.Group(sessionId).SendAsync("ReceiveSql", sql);
    public async Task SendExecutionResult(string sessionId, object result) => await Clients.Group(sessionId).SendAsync("ReceiveExecutionResult", result);
    public async Task SendReport(string sessionId, string report) => await Clients.Group(sessionId).SendAsync("ReceiveReport", report);
    public async Task SendError(string sessionId, string error) => await Clients.Group(sessionId).SendAsync("ReceiveError", error);
}
