using app.Models;
using System.Collections.Generic;
using System.Linq;

namespace app.Services;

public class InventoryService : IInventoryService
{
    private readonly List<InventoryItem> _items;

    public InventoryService()
    {
        _items = new List<InventoryItem>
        {
            new InventoryItem { Id = 1, Name = "Coffee Mug", SKU = "CM-01", Price = 9.99m, Quantity = 50 },
            new InventoryItem { Id = 2, Name = "Notebook", SKU = "NB-02", Price = 4.50m, Quantity = 100 },
            new InventoryItem { Id = 3, Name = "Pen", SKU = "PN-03", Price = 1.20m, Quantity = 200 },
            new InventoryItem { Id = 4, Name = "Laptop Stand", SKU = "LS-04", Price = 35.00m, Quantity = 15 }
        };
    }

    public IEnumerable<InventoryItem> GetAll() => _items;

    public IEnumerable<InventoryItem> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return GetAll();

        query = query.ToLower();
        return _items.Where(i => i.Name.ToLower().Contains(query) || i.SKU.ToLower().Contains(query));
    }

    public InventoryItem? GetById(int id) => _items.FirstOrDefault(i => i.Id == id);

    public void Add(InventoryItem item)
    {
        item.Id = _items.Any() ? _items.Max(i => i.Id) + 1 : 1;
        _items.Add(item);
    }

    public void Update(InventoryItem item)
    {
        var existing = _items.FirstOrDefault(i => i.Id == item.Id);
        if (existing != null)
        {
            existing.Name = item.Name;
            existing.SKU = item.SKU;
            existing.Price = item.Price;
            existing.Quantity = item.Quantity;
        }
    }
}
