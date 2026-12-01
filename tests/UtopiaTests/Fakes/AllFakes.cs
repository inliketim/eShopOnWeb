using UtopiaTests.Fakes.Services;

namespace UtopiaTests.Fakes;

public class AllFakes
{
    public AllFakes()
    {
        CatalogViewModelService = new CatalogViewModelService();
    }

    public CatalogViewModelService CatalogViewModelService { get; }
}
