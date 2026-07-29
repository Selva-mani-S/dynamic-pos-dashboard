using app.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;

namespace app.Pages;

public class IndexModel : PageModel
{
    private readonly ISalesService _salesService;
    private readonly IInventoryService _inventoryService;

    public decimal TotalSales { get; set; }
    public int TotalInventoryItems { get; set; }
    public int LowStockItemsCount { get; set; }

    public IndexModel(ISalesService salesService, IInventoryService inventoryService)
    {
        _salesService = salesService;
        _inventoryService = inventoryService;
    }

    public void OnGet()
    {
        var allSales = _salesService.GetAll();
        TotalSales = allSales.Sum(s => s.Total);

        var allInventory = _inventoryService.GetAll();
        TotalInventoryItems = allInventory.Count();
        LowStockItemsCount = allInventory.Count(i => i.Quantity < 20);
    }
}
