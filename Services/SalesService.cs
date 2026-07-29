using app.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace app.Services;

public class SalesService : ISalesService
{
    private readonly List<SaleTransaction> _transactions;
    private readonly IInventoryService _inventoryService;

    public SalesService(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
        _transactions = new List<SaleTransaction>();

        // Seed some sample data
        var sampleSale = new SaleTransaction
        {
            Id = 1,
            Date = DateTime.Now.AddDays(-1),
            Total = 18.99m,
            Items = new List<SaleItem>
            {
                new SaleItem { InventoryItemId = 1, ItemName = "Coffee Mug", Quantity = 1, UnitPrice = 9.99m },
                new SaleItem { InventoryItemId = 2, ItemName = "Notebook", Quantity = 2, UnitPrice = 4.50m }
            }
        };
        _transactions.Add(sampleSale);
    }

    public IEnumerable<SaleTransaction> GetAll() => _transactions;

    public void RecordSale(SaleTransaction transaction)
    {
        transaction.Id = _transactions.Any() ? _transactions.Max(t => t.Id) + 1 : 1;
        transaction.Date = DateTime.Now;

        // Deduct inventory
        foreach (var item in transaction.Items)
        {
            var inventoryItem = _inventoryService.GetById(item.InventoryItemId);
            if (inventoryItem != null)
            {
                inventoryItem.Quantity -= item.Quantity;
                if (inventoryItem.Quantity < 0) inventoryItem.Quantity = 0; // Simple logic to avoid negative
                _inventoryService.Update(inventoryItem);
            }
        }

        _transactions.Add(transaction);
    }
}
