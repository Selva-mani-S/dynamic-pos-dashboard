using System;
using System.Collections.Generic;

namespace app.Models;

public class SaleTransaction
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public decimal Total { get; set; }
    public List<SaleItem> Items { get; set; } = new List<SaleItem>();
}

public class SaleItem
{
    public int InventoryItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal => Quantity * UnitPrice;
}
