using System.Text.Json.Serialization;

namespace Inventory.Models;

public enum StockLevel { Available, Low, Empty }
public enum ProductIcon { Box, Headphones, Mouse, Keyboard, Monitor, Laptop, Cable, Camera, Drive, Speaker, Router, Phone }

// Неизменяемый товар. При операции создаётся новое состояние, старое остаётся в истории.
public sealed record Product
{
    public Guid Id { get; }
    public string Name { get; }
    public string Sku { get; }
    public string Category { get; }
    public int Quantity { get; }
    public int Minimum { get; }
    public ProductIcon Icon { get; }

    [JsonIgnore]
    public StockLevel Level => Quantity == 0 ? StockLevel.Empty
        : Quantity <= Minimum ? StockLevel.Low : StockLevel.Available;

    public Product(Guid id, string name, string sku, string category,
                   int quantity, int minimum, ProductIcon icon)
    {
        if (quantity < 0 || minimum < 0)
            throw new InventoryException("Остаток и минимальный запас не могут быть отрицательными.");

        Id = id;
        Name = Required(name, "Название", 80);
        Sku = Required(sku, "Артикул", 32).ToUpperInvariant();
        Category = Required(category, "Категория", 40);
        Quantity = quantity;
        Minimum = minimum;
        Icon = icon;
    }

    public Product Edit(string name, string sku, string category, int minimum, ProductIcon icon)
        => new(Id, name, sku, category, Quantity, minimum, icon);

    public Product Receive(int amount)
    {
        CheckAmount(amount);
        if (amount > int.MaxValue - Quantity)
            throw new InventoryException("Слишком большой остаток после поставки.");
        return new Product(Id, Name, Sku, Category, Quantity + amount, Minimum, Icon);
    }

    public Product WriteOff(int amount)
    {
        CheckAmount(amount);
        if (amount > Quantity)
            throw new InventoryException($"Недостаточно товара. На складе {Quantity} шт.");
        return new Product(Id, Name, Sku, Category, Quantity - amount, Minimum, Icon);
    }

    private static void CheckAmount(int amount)
    {
        if (amount <= 0)
            throw new InventoryException("Количество должно быть больше нуля.");
    }

    internal static string Required(string value, string field, int limit)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InventoryException($"Заполните поле «{field}».");
        if (value.Trim().Length > limit)
            throw new InventoryException($"Поле «{field}» допускает до {limit} символов.");
        return value.Trim();
    }
}

public sealed class InventoryException(string message) : Exception(message);
