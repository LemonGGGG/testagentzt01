using System.Net.Http.Json;
public class DifyClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _cfg;
    public DifyClient(HttpClient http, IConfiguration cfg)
    {
        _http = http;
        _cfg = cfg;
    }

    private string BaseUrl => _cfg.GetValue<string>("Dify:BaseUrl");

    // Call planner node (assumes Dify exposes node endpoints; adapt path to your setup)
    public async Task<string> CallPlannerAsync(object payload)
    {
        var resp = await _http.PostAsJsonAsync($"{BaseUrl}/planner", payload);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadAsStringAsync();
    }

    public async Task<string> CallSqlGenAsync(object payload)
    {
        var resp = await _http.PostAsJsonAsync($"{BaseUrl}/sqlgen", payload);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadAsStringAsync();
    }

    public async Task<string> CallSemanticCheckAsync(object payload)
    {
        var resp = await _http.PostAsJsonAsync($"{BaseUrl}/semantic", payload);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadAsStringAsync();
    }

    public async Task<string> CallReportAsync(object payload)
    {
        var resp = await _http.PostAsJsonAsync($"{BaseUrl}/report", payload);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadAsStringAsync();
    }
}
