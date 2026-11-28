
using Fizzler.Systems.HtmlAgilityPack;
using HtmlAgilityPack;
using Microsoft.AspNetCore.TestHost;
using UtopiaTests;
using Xunit;

namespace Microsoft.eShopWeb.UtopiaTests.CatalogTests;

public sealed class HomePage
{
    [Fact]
    public async Task HomePage_RendersTitle_AndCatalogButton()
    {
        // Similar to End To End test CatalogTests. Checks for rendering of HTML rather than in-browser visiblity,
        // so it's not identical but we should be able to make it much faster than the end to end test.
        // TODO: Explicitly set up an expectation about how many items we are rendering, and test the number of catalogButtons.
        var cancellationToken = TestContext.Current.CancellationToken;

        var app = await TestApplication.GetTestApplication(cancellationToken);
        using HttpClient client = app.GetTestClient();
        var response = await client.GetAsync("/", cancellationToken);
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        var rawContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(rawContent);
        var root = doc.DocumentNode;
        var titleContent = root.QuerySelector("title")?.InnerText;
        Assert.Equal("Catalog - Microsoft.eShopOnWeb", titleContent);
        var catalogButtons = root.QuerySelectorAll("input.esh-catalog-button").ToList();
        Assert.NotEmpty(catalogButtons);
    }
}
