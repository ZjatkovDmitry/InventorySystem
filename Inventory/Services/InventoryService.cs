using Inventory.Models;

namespace Inventory.Services;

public sealed class InventoryService : IInventoryService
{
    private readonly object _gate = new();
    private readonly InventoryFile _file;
    private InventorySnapshot _state;

    public event Action? Changed;

    public InventoryService(InventoryFile file, bool demo)
    {
        _file = file;
        _state = file.Load() ?? (demo ? DemoData.Create() : new InventorySnapshot([], []));
    }

    public InventorySnapshot GetSnapshot()
    {
        lock (_gate)
            return new InventorySnapshot(_state.Products.ToArray(), _state.Operations.ToArray());
    }

    public Product Add(string name, string sku, string category, int quantity, int minimum, ProductIcon icon)
    {
        var product = new Product(Guid.NewGuid(), name, sku, category, quantity, minimum, icon);
        Commit((products, log) =>
        {
            CheckSku(products, product);
            products.Insert(0, product);
            if (quantity > 0)
                log.Insert(0, new OpeningBalance(log.Count + 1L, DateTimeOffset.Now, product));
        });
        return product;
    }

    public void Edit(Product original, string name, string sku, string category, int minimum, ProductIcon icon)
    {
        Commit((products, _) =>
        {
            int index = Find(products, original.Id, original);
            var edited = original.Edit(name, sku, category, minimum, icon);
            CheckSku(products, edited);
            products[index] = edited;
        });
    }

    public void Delete(Product original)
    {
        Commit((products, _) =>
        {
            int index = Find(products, original.Id, original);
            if (products[index].Quantity != 0)
                throw new InventoryException("Перед удалением спишите остаток товара.");
            products.RemoveAt(index);
        });
    }

    public void Receive(Guid id, int quantity, string supplier)
    {
        supplier = Product.Required(supplier, "Поставщик", 100);
        Commit((products, log) =>
        {
            int i = Find(products, id);
            products[i] = products[i].Receive(quantity);
            log.Insert(0, new Supply(log.Count + 1L, DateTimeOffset.Now, products[i], quantity, supplier));
        });
    }

    public void WriteOff(Guid id, int quantity, string reason)
    {
        reason = Product.Required(reason, "Причина списания", 100);
        Commit((products, log) =>
        {
            int i = Find(products, id);
            products[i] = products[i].WriteOff(quantity);
            log.Insert(0, new WriteOff(log.Count + 1L, DateTimeOffset.Now, products[i], quantity, reason));
        });
    }

    // Копии коллекций позволяют отменить изменение при ошибке проверки или записи.
    private void Commit(Action<List<Product>, List<StockOperation>> change)
    {
        lock (_gate)
        {
            var products = _state.Products.ToList();
            var log = _state.Operations.ToList();
            change(products, log);
            var next = new InventorySnapshot(products, log);
            _file.Save(next);
            _state = next;
        }
        // Обновление компонентов выполняется уже за пределами блокировки.
        Changed?.Invoke();
    }

    private static int Find(List<Product> products, Guid id, Product? original = null)
    {
        int i = products.FindIndex(p => p.Id == id);
        if (i < 0)
            throw new InventoryException("Товар уже удалён.");
        if (original is not null && original != products[i])
            throw new InventoryException("Товар изменился в другом окне. Откройте карточку заново.");
        return i;
    }

    private static void CheckSku(List<Product> products, Product product)
    {
        if (products.Any(p => p.Id != product.Id && p.Sku == product.Sku))
            throw new InventoryException("Товар с таким артикулом уже существует.");
    }
}
