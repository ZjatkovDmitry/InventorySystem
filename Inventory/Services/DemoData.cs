using Inventory.Models;

namespace Inventory.Services;

internal static class DemoData
{
    public static InventorySnapshot Create()
    {
        var products = new List<Product>();
        var log = new List<StockOperation>();
        var start = DateTimeOffset.Now.AddDays(-12);
        string[] suppliers = ["ТехноОпт", "Север Трейд", "Город электроники", "Микроника"];

        void Add(string name, string sku, string category, int stock, int min, ProductIcon icon, int issued = 0)
        {
            var date = start.AddHours(products.Count * 14);
            var received = new Product(Guid.NewGuid(), name, sku, category, stock + issued, min, icon);
            log.Add(new Supply(log.Count + 1, date, received, received.Quantity, suppliers[products.Count % 4]));
            var current = received;
            if (issued > 0)
            {
                current = received.WriteOff(issued);
                log.Add(new WriteOff(log.Count + 1, date.AddHours(4), current, issued, "Выдача в отдел продаж"));
            }
            products.Add(current);
        }

        Add("Наушники Sony WH-1000XM5", "AUD-001", "Аудио", 24, 5, ProductIcon.Headphones, 6);
        Add("Мышь Logitech MX Master 3S", "PER-002", "Периферия", 4, 10, ProductIcon.Mouse, 16);
        Add("Клавиатура Keychron K2", "PER-003", "Периферия", 18, 8, ProductIcon.Keyboard);
        Add("Монитор Dell UltraSharp 27″", "MON-004", "Мониторы", 0, 3, ProductIcon.Monitor, 8);
        Add("Кабель USB-C, 1 м", "ACC-005", "Аксессуары", 128, 30, ProductIcon.Cable, 22);
        Add("Ноутбук MacBook Air 13″", "LPT-006", "Ноутбуки", 3, 5, ProductIcon.Laptop, 7);
        Add("Веб-камера Logitech C920", "PER-007", "Периферия", 16, 5, ProductIcon.Camera);
        Add("SSD Samsung T7 1 ТБ", "MEM-008", "Накопители", 32, 10, ProductIcon.Drive);
        Add("Колонка JBL Flip 6", "AUD-009", "Аудио", 10, 4, ProductIcon.Speaker, 2);
        Add("Роутер TP-Link Archer AX55", "NET-010", "Сетевое оборудование", 5, 5, ProductIcon.Router, 7);
        Add("Кабель HDMI, 2 м", "ACC-011", "Аксессуары", 84, 20, ProductIcon.Cable);
        Add("Смартфон Google Pixel 8", "MOB-012", "Смартфоны", 7, 3, ProductIcon.Phone);
        Add("Мышь Logitech M650", "PER-013", "Периферия", 0, 6, ProductIcon.Mouse, 15);
        Add("Монитор LG UltraGear 24″", "MON-014", "Мониторы", 11, 5, ProductIcon.Monitor);
        Add("Наушники Marshall Major IV", "AUD-015", "Аудио", 27, 8, ProductIcon.Headphones);
        Add("SSD Kingston XS1000 2 ТБ", "MEM-016", "Накопители", 36, 10, ProductIcon.Drive);
        Add("Ноутбук Lenovo IdeaPad 5", "LPT-017", "Ноутбуки", 14, 4, ProductIcon.Laptop, 2);
        Add("Клавиатура Logitech K380", "PER-018", "Периферия", 23, 8, ProductIcon.Keyboard, 7);
        log.Reverse();
        return new InventorySnapshot(products, log);
    }
}
