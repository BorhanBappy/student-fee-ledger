using FeeLedger.Api.Modules.Billing;
using FeeLedger.Api.Modules.Catalog;
using FeeLedger.Api.Modules.Enrollment;
using FeeLedger.Api.Modules.Organization;
using FeeLedger.Api.Modules.Reports;
using FeeLedger.Api.Shared.Data;
using FeeLedger.Api.Shared.Errors;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>((services, options) =>
    options.UseNpgsql(services.GetRequiredService<IConfiguration>().GetConnectionString("Postgres")));

// Without this, unreadable JSON gets an empty 400 outside Development and the handler below never sees it.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.AddScoped<IUnitOfWork>(services => services.GetRequiredService<AppDbContext>());
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddCatalog();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<AppExceptionHandler>();
// Several features have a nested class called "Request". Prefix the owner's name,
// otherwise they all collapse into one schema in the API document.
builder.Services.AddOpenApi(options => options.CreateSchemaReferenceId = type =>
{
    var id = OpenApiOptions.CreateDefaultSchemaReferenceId(type);
    return id is null ? null : type.Type.DeclaringType?.Name + id;
});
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
app.MapScalarApiReference();
app.MapOrganization();
app.MapCatalog();
app.MapEnrollment();
app.MapBilling();
app.MapReports();

app.Run();
