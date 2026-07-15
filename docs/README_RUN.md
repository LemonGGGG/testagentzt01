# README_RUN

This package contains a .NET 10 scaffold and Dify prompt templates for the DataAgent-style orchestrator.

Files included:
- demo/demo_schema.sql  -- MySQL demo schema and sample data
- dotnet/Orchestrator.Api/ -- .NET 10 WebAPI scaffold
- dify/prompts/ -- Dify node prompts (System + User) and few-shot examples

Quick start:
1. Import demo schema into MySQL:
   mysql -u root -p < demo/demo_schema.sql

2. Edit dotnet/Orchestrator.Api/appsettings.json and fill in your Dify and RagFlow endpoints and MySQL connection string.

3. Build and run the API:
   dotnet restore
   dotnet build
   dotnet run --project dotnet/Orchestrator.Api

4. Use a SignalR client to join the session group (sessionId) and POST a query:
   curl -X POST "http://localhost:5000/api/agents/1/query" -H "Content-Type: application/json" -d '{"query":"帮我分析上个月的销售情况","options":{"humanFeedback":false,"nl2sqlOnly":false}}'

Notes:
- Replace Dify endpoints in appsettings.json with your actual Dify flow endpoints.
- RagFlow endpoints should return JSON { schemaInfo, businessKnowledge } for a given agent.
- This scaffold uses a simple single-tenant connection string; replace DbConfigProvider with a per-agent lookup for production.
