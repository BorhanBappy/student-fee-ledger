using FeeLedger.Api.Modules.Catalog;
using FeeLedger.Api.Modules.Organization;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>((services, options) =>
    options.UseNpgsql(services.GetRequiredService<IConfiguration>().GetConnectionString("Postgres")));

// Without this, unreadable JSON gets an empty 400 outside Development and the handler below never sees it.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.AddCatalog();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration["Cors:Origin"]!)
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

// Apply pending migrations on startup. EF Core takes a database lock while doing this,
// so several instances can start at the same time.
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors();
app.MapOpenApi();
app.MapOrganization();
app.MapCatalog();

app.Run();
