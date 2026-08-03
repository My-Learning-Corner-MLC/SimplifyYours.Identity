using IdentityService.Api.Endpoints;
using IdentityService.Api.Middleware;
using IdentityService.Api.Observability;
using IdentityService.Api.Responses;
using IdentityService.Application;
using IdentityService.Infrastructure;
using IdentityService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceObservability("identity-service");
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddRazorPages();

var app = builder.Build();

// Creates the database (if missing) and applies pending migrations. Idempotent,
// so safe on every startup -- needed because containerized environments have no
// separate "run dotnet ef database update" step before the app starts.
using (var migrationScope = app.Services.CreateScope())
{
    migrationScope.ServiceProvider.GetRequiredService<IdentityServiceDbContext>().Database.Migrate();
}

app.UseFriendlyErrorResponses();
app.UseRequestLogging();
app.UseStaticFiles();
app.UseHostedSignInRequestValidation();
app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapPingEndpoints();
app.MapRazorPages();

app.Run();
