using app.Models;
using System.Collections.Generic;

namespace app.Services;

public interface IInventoryService
{
    IEnumerable<InventoryItem> GetAll();
    IEnumerable<InventoryItem> Search(string query);
    InventoryItem? GetById(int id);
    void Add(InventoryItem item);
    void Update(InventoryItem item);
}
