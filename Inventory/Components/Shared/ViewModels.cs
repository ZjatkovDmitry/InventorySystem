using Inventory.Models;

namespace Inventory.Components.Shared;

public enum DialogKind { Add, Edit, Receive, WriteOff, Delete, Details, Alerts }
public record DialogRequest(DialogKind Kind, Product? Item = null);

public static class Display
{
    public static string Status(StockLevel level) => level switch
    {
        StockLevel.Available => "В наличии",
        StockLevel.Low => "Мало",
        _ => "Нет в наличии"
    };

    public static string IconName(ProductIcon icon) => icon switch
    {
        ProductIcon.Headphones => "Наушники",
        ProductIcon.Mouse => "Мышь",
        ProductIcon.Keyboard => "Клавиатура",
        ProductIcon.Monitor => "Монитор",
        ProductIcon.Laptop => "Ноутбук",
        ProductIcon.Cable => "Кабель",
        ProductIcon.Camera => "Веб-камера",
        ProductIcon.Drive => "Накопитель",
        ProductIcon.Speaker => "Колонка",
        ProductIcon.Router => "Роутер",
        ProductIcon.Phone => "Смартфон",
        _ => "Коробка"
    };

    public static string OperationName(StockOperation op) => op switch
    {
        Supply => "Поставка",
        WriteOff => "Списание",
        _ => "Начальный остаток"
    };

    public static string Signed(StockOperation op) => op.SignedQuantity().ToString("+0;−0;0");

    public static bool Matches(Product p, string query) =>
        p.Name.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ||
        p.Sku.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase);
}

public enum WarehouseSection { Catalog, Supplies, History }
