using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// register services
builder.Services.AddSingleton<DifyClient>();
builder.Services.AddSingleton<RagFlowClient>();
builder.Services.AddScoped<DbConfigProvider>();
builder.Services.AddScoped<SqlExecutor>();
builder.Services.AddScoped<OrchestrationService>();
builder.Services.AddScoped<AuditService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.MapHub<StreamHub>("/streamHub");

app.Run();
