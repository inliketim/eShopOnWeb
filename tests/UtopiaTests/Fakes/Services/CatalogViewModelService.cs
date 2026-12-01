using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.eShopWeb.Web.Services;
using Microsoft.eShopWeb.Web.ViewModels;

namespace UtopiaTests.Fakes.Services;

public class CatalogViewModelService : ICatalogViewModelService
{
    public CatalogViewModelService()
    {
        BuildFakeCatalogItems(2);
    }

    private List<CatalogItemViewModel> _catalogItems = [];


    // Default "Happy Path" State:
    private List<SelectListItem> _brands =
    [
        new SelectListItem { Value = "1", Text = "Brand 1" },
        new SelectListItem { Value = "2", Text = "Brand 2" }
    ];

    // Default "Happy Path" State:
    private List<SelectListItem> _types =
    [
        new SelectListItem { Value = "1", Text = "Type 1" },
        new SelectListItem { Value = "2", Text = "Type 2" }
    ];

    // Public API:
    public Task<IEnumerable<SelectListItem>> GetBrands()
    {
        return Task.FromResult<IEnumerable<SelectListItem>>(_brands);
    }

    public Task<CatalogIndexViewModel> GetCatalogItems(int pageIndex, int itemsPage, int? brandId, int? typeId)
    {

        var catalogIndexViewModel = new CatalogIndexViewModel
        {
            CatalogItems = _catalogItems,
            PaginationInfo = new PaginationInfoViewModel
            {
                ActualPage = pageIndex,
                ItemsPerPage = itemsPage,
                TotalItems = _catalogItems.Count,
                TotalPages = 1
            }
        };

        return Task.FromResult(catalogIndexViewModel);
    }

    public Task<IEnumerable<SelectListItem>> GetTypes()
    {
        return Task.FromResult<IEnumerable<SelectListItem>>(_types);
    }

    // Test setup methods:
    public void ClearCatalogItems()
    {
        _catalogItems.Clear();
    }
    public void AddCatalogItem(CatalogItemViewModel item)
    {
        _catalogItems.Add(item);
    }
    public List<CatalogItemViewModel> BuildFakeCatalogItems(int count)
    {
        _catalogItems = new List<CatalogItemViewModel>();
        for (int i = 1; i <= count; i++)
        {
            _catalogItems.Add(new CatalogItemViewModel
            {
                Id = i,
                Name = $"Item {i}",
                Price = i * 10.0m
            });
        }
        return _catalogItems;
    }

}