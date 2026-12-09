using FeeLedger.Api.Modules.Catalog.Caching;
using FeeLedger.Api.Modules.Catalog.Features;
using StackExchange.Redis;

namespace FeeLedger.Api.Modules.Catalog;

public static class CatalogModule
{
    public static IServiceCollection AddCatalog(this IServiceCollection services)
    {
        services.AddSingleton<IConnectionMultiplexer>(provider =>
        {
            var connection = provider.GetRequiredService<IConfiguration>().GetConnectionString("Redis")!;
            var options = ConfigurationOptions.Parse(connection);

            // The application must work without Redis: do not fail at startup, and do not queue commands.
            options.AbortOnConnectFail = false;
            options.BacklogPolicy = BacklogPolicy.FailFast;
            options.ConnectTimeout = 1000;
            options.AsyncTimeout = 1000;

            return ConnectionMultiplexer.Connect(options);
        });
        services.AddSingleton<ProgramListCache>();

        return services;
    }

    public static IEndpointRouteBuilder MapCatalog(this IEndpointRouteBuilder app)
    {
        var programs = app.MapGroup("/programs").WithTags("Programs");
        programs.MapPost("/", CreateProgram.Handle);
        programs.MapGet("/", GetPrograms.Handle);
        programs.MapPost("/{programId:guid}/courses", AddCourse.Handle);

        app.MapPatch("/courses/{courseId:guid}", ChangeCourseFee.Handle).WithTags("Programs");

        return app;
    }
}
