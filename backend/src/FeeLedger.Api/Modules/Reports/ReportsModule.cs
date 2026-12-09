using FeeLedger.Api.Modules.Reports.Features;

namespace FeeLedger.Api.Modules.Reports;

/// <summary>Read-only reports. They read the tables of other modules and write nothing.</summary>
public static class ReportsModule
{
    public static IEndpointRouteBuilder MapReports(this IEndpointRouteBuilder app)
    {
        var branch = app.MapGroup("/branches/{branchId:guid}").WithTags("Reports");
        branch.MapGet("/collections", GetDailyCollection.Handle);
        branch.MapGet("/dues", GetBranchDues.Handle);

        app.MapGet("/collections", GetCollectionSummary.Handle).WithTags("Reports");

        return app;
    }
}
