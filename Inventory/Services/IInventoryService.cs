using Inventory.Models;

namespace Inventory.Services;

public record InventorySnapshot(IReadOnlyList<Product> Products, IReadOnlyList<StockOperation> Operations)
{
    public IEnumerable<Product> Alerts => Products.Where(p => p.Level != StockLevel.Available);
}

public interface IInventoryService
{
    event Action? Changed;
    InventorySnapshot GetSnapshot();
    Product Add(string name, string sku, string category, int quantity, int minimum, ProductIcon icon);
    void Edit(Product original, string name, string sku, string category, int minimum, ProductIcon icon);
    void Delete(Product original);
    void Receive(Guid id, int quantity, string supplier);
    void WriteOff(Guid id, int quantity, string reason);
}
