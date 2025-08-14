using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks()
    .AddCheck("basic_check", () => HealthCheckResult.Healthy("Service is OK"));

var app = builder.Build();
app.MapHealthChecks("/health");
app.Run();