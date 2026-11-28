using Ardalis.ListStartupServices;
using FastEndpoints;
using Microsoft.AspNetCore.Identity;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.Infrastructure;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.eShopWeb.Web.Areas.Identity.Helpers;
using Microsoft.eShopWeb.Web.Configuration;
using Microsoft.eShopWeb.Web.Extensions;
using NimblePros.Metronome;

public class EShopWebBuilder
{
    public static WebApplicationBuilder Create(WebApplicationOptions options)
    {
        var builder = WebApplication.CreateBuilder(options);

        // Add service defaults & Aspire components.
        builder.AddAspireServiceDefaults();

        builder.Services.AddDatabaseContexts(builder.Environment, builder.Configuration);

        builder.Services.AddCookieSettings();
        builder.Services.AddCookieAuthentication();

        builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                   .AddDefaultUI()
                   .AddEntityFrameworkStores<AppIdentityDbContext>()
                   .AddDefaultTokenProviders();

        var gitHubClientId = builder.Configuration["GitHub:ClientId"] ?? string.Empty;

        if (!string.IsNullOrEmpty(gitHubClientId))
        {
            builder.Services.AddAuthentication()
                .AddOAuth("GitHub", "GitHub", options =>
                {
                    options.ClientId = gitHubClientId;
                    options.ClientSecret = builder.Configuration["GitHub:ClientSecret"] ?? string.Empty;
                    options.CallbackPath = "/signin-github";
                    options.AuthorizationEndpoint = "https://github.com/login/oauth/authorize";
                    options.TokenEndpoint = "https://github.com/login/oauth/access_token";
                    options.UserInformationEndpoint = "https://api.github.com/user";
                    options.UsePkce = false; // PKCE not supported by GitHub       
                    options.SaveTokens = true;
                    options.ClaimsIssuer = "GitHub";
                    options.Events = new Microsoft.AspNetCore.Authentication.OAuth.OAuthEvents
                    {
                        OnCreatingTicket = GitHubClaimsHelper.OnOAuthCreatingTicket
                    };
                });
        }

        builder.Services.AddJwtSettings(builder.Configuration, builder.Environment);
        builder.Services.AddScoped<ITokenClaimsService, IdentityTokenClaimService>();
        builder.Services.AddCoreServices(builder.Configuration);
        builder.Services.AddWebServices(builder.Configuration);

        // Add memory cache services
        builder.Services.AddMemoryCache();
        builder.Services.AddRazorPages(options =>
        {
            options.Conventions.AuthorizePage("/Basket/Checkout");
        });
        builder.Services.AddHttpContextAccessor();

        // API endpoints live in Endpoints/. Only scan this assembly: the default scans every loaded
        // assembly, which would also pick up PublicApi's endpoints when both are loaded (e.g. in tests).
        builder.Services.AddFastEndpoints(o =>
        {
            o.DisableAutoDiscovery = true;
            o.Assemblies = [typeof(Program).Assembly];
        });

        builder.Services.AddCustomHealthChecks();

        builder.Services.Configure<ServiceConfig>(config =>
        {
            config.Services = new List<ServiceDescriptor>(builder.Services);
            config.Path = "/allservices";
        });

        builder.Services.AddBlazor(builder.Configuration);

        builder.Services.AddMetronome();
        builder.AddSeqEndpoint(connectionName: "seq");

        builder.Services.AddDatabaseDeveloperPageExceptionFilter();
        return builder;
    }
}