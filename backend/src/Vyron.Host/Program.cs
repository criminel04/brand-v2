using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.RateLimiting;
using Vyron.Entitlements;
using Vyron.Host;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddSingleton(_ => CatalogLoader.LoadFromFile(Path.Combine(AppContext.BaseDirectory, "catalog.v0.json")));
builder.Services.AddSingleton<EntitlementEngine>();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 300, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    options.AddPolicy("auth", ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});

var app = builder.Build();

app.UseExceptionHandler();
app.Use(SecurityHeaders.Apply);
app.UseRateLimiter();

app.MapGet("/healthz", () => Results.Ok(new { status = "ok" })).WithMetadata(new AnonymousEndpoint());

// Example of the mandatory declaration: every /api endpoint names its feature id (or is explicitly anonymous).
app.MapGet("/api/v0/catalog/summary", (EntitlementEngine engine) =>
        Results.Ok(new { startFeatures = Enum.GetValues<PlanId>().Select(p => new { plan = p.ToString(), note = "summary only" }) }))
    .WithMetadata(new RequiresFeature("reports.basic"));

EndpointGuard.Verify(app.Services.GetRequiredService<EndpointDataSource>());

app.Run();
