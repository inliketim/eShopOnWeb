using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.eShopWeb.Web.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using UtopiaTests.Fakes;

namespace UtopiaTests;

public static class TestApplication
{
    public async static Task<WebApplication> GetTestApplication(AllFakes allFakes, CancellationToken cancellationToken = default)
    {
        var args = new[] { "--UseOnlyInMemoryDatabase=true" };
        var options = new WebApplicationOptions
        {
            Args = args,
            EnvironmentName = "Development",
            ApplicationName = typeof(EShopWebApplication).Assembly.FullName
        };
        var builder = EShopWebBuilder.Create(options);
        builder.Services.Replace(ServiceDescriptor.Scoped<ICatalogViewModelService>(_ => allFakes.CatalogViewModelService));
        builder.Environment.EnvironmentName = "Development";
        builder.WebHost.UseTestServer();
        var app = EShopWebApplication.Build(builder).Result;
        await app.StartAsync(cancellationToken);
        return app;
    }
}
