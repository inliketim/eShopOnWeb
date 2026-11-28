var builder = EShopWebBuilder.Create(new WebApplicationOptions
{
    Args = args
});
var app = EShopWebApplication.Build(builder).Result;
app.Run();
