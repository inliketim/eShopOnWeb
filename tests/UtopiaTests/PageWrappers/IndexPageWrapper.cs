
using Fizzler.Systems.HtmlAgilityPack;
using HtmlAgilityPack;
public class IndexPageWrapper
{

    private HtmlNode Root { get; }
    private string? _cachedTitleContent = null;
    private IEnumerable<HtmlNode>? _cachedCatalogButtons = null;

    public IndexPageWrapper(string htmlContent)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(htmlContent);
        Root = doc.DocumentNode;
    }

    public string? TitleContent => _cachedTitleContent ??= Root.QuerySelector("title")?.InnerText;
    public IEnumerable<HtmlNode> CatalogButtons => _cachedCatalogButtons ??= Root.QuerySelectorAll("input.esh-catalog-button");

}