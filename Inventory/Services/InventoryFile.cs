using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Inventory.Models;

namespace Inventory.Services;

public sealed class InventoryFile(string path)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
        Converters = { new JsonStringEnumConverter() }
    };

    private record Data(List<Product> Products, List<StockOperation> Operations);

    public InventorySnapshot? Load()
    {
        if (!File.Exists(path)) return null;
        using var stream = File.OpenRead(path);
        var data = JsonSerializer.Deserialize<Data>(stream, Options)
            ?? throw new InvalidDataException("Пустой файл склада.");
        return new InventorySnapshot(data.Products, data.Operations);
    }

    public void Save(InventorySnapshot snapshot)
    {
        string temp = path + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            using (var stream = File.Create(temp))
            {
                JsonSerializer.Serialize(stream, new Data(snapshot.Products.ToList(), snapshot.Operations.ToList()), Options);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temp, path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InventoryException("Не удалось записать файл склада. Проверьте права на папку и место на диске.");
        }
    }
}
