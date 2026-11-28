using FastEndpoints;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.eShopWeb.Web;
using Microsoft.eShopWeb.Web.Extensions;
public class EShopWebApplication
{
    public async static Task<WebApplication> Build(WebApplicationBuilder builder)
    {
        
        var app = builder.Build();

        app.Logger.LogInformation("App created...");

        await app.SeedDatabaseAsync();

        var catalogBaseUrl = builder.Configuration.GetValue(typeof(string), "CatalogBaseUrl") as string;
        if (!string.IsNullOrEmpty(catalogBaseUrl))
        {
            app.Use((context, next) =>
            {
                context.Request.PathBase = new PathString(catalogBaseUrl);
                return next();
            });
        }


        app.UseCustomHealthChecks();

        app.UseTroubleshootingMiddlewares();

        app.UseHttpsRedirection();
        app.UseBlazorFrameworkFiles();
        app.UseStaticFiles();
        app.UseRouting();

        app.UseCookiePolicy();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseMiddleware<UserContextEnrichmentMiddleware>();
        app.UseFastEndpoints();
        app.MapRazorPages();
        app.MapHealthChecks("home_page_health_check", new HealthCheckOptions { Predicate = check => check.Tags.Contains("homePageHealthCheck") });
        app.MapHealthChecks("api_health_check", new HealthCheckOptions { Predicate = check => check.Tags.Contains("apiHealthCheck") });
        // Liveness only (the "self" check from the Aspire service defaults). The AppHost waits on it before
        // starting PublicApi, so it must not depend on PublicApi the way /health does.
        app.MapHealthChecks("/alive", new HealthCheckOptions { Predicate = check => check.Tags.Contains("live") });
        //endpoints.MapBlazorHub("/admin");
        app.MapFallbackToFile("index.html");

        app.Logger.LogInformation("LAUNCHING");
        return app;
    }
}