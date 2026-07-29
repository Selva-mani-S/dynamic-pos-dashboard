using app.Models;
using app.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace app.Pages;

public class InventoryModel : PageModel
{
    private readonly IInventoryService _inventoryService;

    public InventoryModel(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public IEnumerable<InventoryItem> Items { get; set; } = new List<InventoryItem>();

    public void OnGet()
    {
        Items = _inventoryService.GetAll();
    }

    public IActionResult OnGetSearch(string q)
    {
        var items = _inventoryService.Search(q);
        return Partial("_InventoryTable", items);
    }

    public IActionResult OnPostAdd([FromForm] InventoryItem item)
    {
        _inventoryService.Add(item);
        var items = _inventoryService.GetAll();
        // Return full view for simplicity, though HTMX could swap just table
        return RedirectToPage();
    }
}
