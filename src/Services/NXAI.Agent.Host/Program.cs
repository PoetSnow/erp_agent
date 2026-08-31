using NXAI.Agent.Application;
using NXAI.Agent.Host;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddNxaiAgentApplication(builder.Configuration);
builder.Services.AddNxaiAgentTelemetry(builder.Configuration, builder.Environment);
builder.Services.AddControllers()
    .AddApplicationPart(typeof(NXAI.Agent.Application.Controllers.AgentChatController).Assembly);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "NXAI Enterprise Agent", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    service = "nxai-agent",
    layers = new[]
    {
        "Identity", "Context", "Runtime", "Capability", "Tooling",
        "Policy", "Integration", "Knowledge", "Audit", "Telemetry"
    },
    downstream = "Integration adapters only (host/external)",
    telemetry = "OpenTelemetry ActivitySource=NXAI.Agent",
    note = "No Brain/ERP DB"
}));

app.MapControllers();

await app.RunAsync();
