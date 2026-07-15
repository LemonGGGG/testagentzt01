public class DbConfigProvider
{
    private readonly IConfiguration _cfg;
    public DbConfigProvider(IConfiguration cfg) { _cfg = cfg; }

    // Simple implementation: single demo connection (production: lookup per-agent from meta DB)
    public string GetConnectionStringForAgent(long agentId)
    {
        // TODO: replace with per-tenant lookup
        return _cfg.GetConnectionString("TenantDb");
    }
}
