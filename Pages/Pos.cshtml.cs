using app.Models;
using app.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace app.Pages;

public class PosModel : PageModel
{
    private readonly IInventoryService _inventoryService;
    private readonly ISalesService _salesService;

    public PosModel(IInventoryService inventoryService, ISalesService salesService)
    {
        _inventoryService = inventoryService;
        _salesService = salesService;
    }

    public IEnumerable<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

    public void OnGet()
    {
        InventoryItems = _inventoryService.GetAll();
    }

    public IActionResult OnPostCheckout([FromBody] SaleTransaction transaction)
    {
        if (transaction == null || transaction.Items == null || transaction.Items.Count == 0)
        {
            return BadRequest("Transaction is invalid.");
        }

        _salesService.RecordSale(transaction);

        // HTMX can swap the content or redirect
        // For simplicity, we trigger a redirect using HTMX headers
        Response.Headers.Append("HX-Redirect", "/Index");
        return Content("Success");
    }
}
