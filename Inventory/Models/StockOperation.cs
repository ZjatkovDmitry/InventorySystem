using System.Text.Json.Serialization;

namespace Inventory.Models;

// Product хранит состояние на момент завершения операции.
[JsonDerivedType(typeof(Supply), "supply")]
[JsonDerivedType(typeof(WriteOff), "writeOff")]
[JsonDerivedType(typeof(OpeningBalance), "opening")]
public abstract record StockOperation(long Number, DateTimeOffset Date, Product Product, int Quantity)
{
    public abstract int SignedQuantity();
    public abstract string Description();
}

public sealed record Supply(long Number, DateTimeOffset Date, Product Product, int Quantity, string Supplier)
    : StockOperation(Number, Date, Product, Quantity)
{
    public override int SignedQuantity() => Quantity;
    public override string Description() => Supplier;
}

public sealed record WriteOff(long Number, DateTimeOffset Date, Product Product, int Quantity, string Reason)
    : StockOperation(Number, Date, Product, Quantity)
{
    public override int SignedQuantity() => -Quantity;
    public override string Description() => Reason;
}

public sealed record OpeningBalance(long Number, DateTimeOffset Date, Product Product)
    : StockOperation(Number, Date, Product, Product.Quantity)
{
    public override int SignedQuantity() => Quantity;
    public override string Description() => "Создание карточки товара";
}
