using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;

namespace UtopiaTests;

public static class TestApplication
{
    public async static Task<WebApplication> GetTestApplication(CancellationToken cancellationToken = default)
    {
        var args = new[] { "--UseOnlyInMemoryDatabase=true" };
        var options = new WebApplicationOptions
        {
            Args = args,
            EnvironmentName = "Development",
            ApplicationName = typeof(EShopWebApplication).Assembly.FullName
        };
        var builder = EShopWebBuilder.Create(options);
        builder.Environment.EnvironmentName = "Development";
        builder.WebHost.UseTestServer();
        var app = EShopWebApplication.Build(builder).Result;
        await app.StartAsync(cancellationToken);
        return app;
    }
}
