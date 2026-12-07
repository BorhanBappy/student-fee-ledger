using FeeLedger.Api.Modules.Organization.Features;

namespace FeeLedger.Api.Modules.Organization;

public static class OrganizationModule
{
    public static IEndpointRouteBuilder MapOrganization(this IEndpointRouteBuilder app)
    {
        var branches = app.MapGroup("/branches").WithTags("Branches");
        branches.MapPost("/", CreateBranch.Handle);
        branches.MapGet("/", GetBranches.Handle);

        return app;
    }
}
