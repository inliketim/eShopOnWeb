
using Microsoft.AspNetCore.TestHost;
using UtopiaTests;
using UtopiaTests.Fakes;
using Xunit;

namespace Microsoft.eShopWeb.UtopiaTests.CatalogTests;

public sealed class IndexPage
{
    [Fact]
    public async Task IndexPage_RendersTitle_AndCatalogButton()
    {
        // Similar to End To End test CatalogTests. Checks for rendering of HTML rather than in-browser visiblity,
        // so it's not identical but we should be able to make it much faster than the end to end test.
        // TODO: Explicitly set up an expectation about how many items we are rendering, and test the number of catalogButtons.
        var cancellationToken = TestContext.Current.CancellationToken;

        // We only set up the app once, for speed. This means we will need to clear
        //  any state between tests in the near future. Implementation TBD.
        // Alternatively, make setting up the app and client fast enough to repeat for each test.
        var allFakes = new AllFakes();
        var app = await TestApplication.GetTestApplication(allFakes, cancellationToken);
        using HttpClient client = app.GetTestClient();

        // arrange:
        int numberOfCatalogItems = 3;
        allFakes.CatalogViewModelService.BuildFakeCatalogItems(numberOfCatalogItems);

        // Make multiple requests so we can get better information about how long this takes to run.
        // TODO: Get rid of the loop and just run this once, after we believe it's fast enough.
        for (int i = 0; i < 10; i++){
            // act:
            var response = await client.GetAsync("/", cancellationToken);
            var rawContent = await response.Content.ReadAsStringAsync(cancellationToken);
            var indexPage = new IndexPageWrapper(rawContent);
            // assert:
            Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
            var titleContent = indexPage.TitleContent;
            Assert.Equal("Catalog - Microsoft.eShopOnWeb", titleContent);
            var catalogButtons = indexPage.CatalogButtons.ToList();
            Assert.NotEmpty(catalogButtons);
            Assert.Equal(numberOfCatalogItems, catalogButtons.Count);
        }
    }
}
