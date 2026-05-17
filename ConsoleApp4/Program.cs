using ConsoleApp4;

class Program
{ 
    static void Main()
    {
        var catBooks = new CategoryInfo("Книги", "BOOK");
        var catHardware = new CategoryInfo("Электроника", "ELEC");
        var catTools = new CategoryInfo("Инструменты", "TOOL");

        var manager = new WarehouseManager<IInventoryItem>();

        LowStockAlertHandler alertHandler = (name, qty) =>
            Console.WriteLine($"Низкий остаток: «{name}» — {qty} шт.");
        manager.OnLowStock += alertHandler;

        manager.Add(new Book("Мёртвые души", "Гоголь", 1200m, 20, catBooks));
        manager.Add(new Book("Преступление и наказание", "Достоевский", 1800m, 3, catBooks));
        manager.Add(new HardwarePart("Процессор i9", "CPU-001", 55000m, 12, catHardware));
        manager.Add(new HardwarePart("SSD 1TB", "SSD-001", 8500m, 5, catHardware));
        manager.Add(new HardwarePart("Дрель Bosch", "DRL-001", 4200m, 30, catTools));

        manager.UpdateQuantity("Мёртвые души", 4);
        manager.UpdateQuantity("Процессор i9", 1);

        manager.OnLowStock -= alertHandler;
        manager.UpdateQuantity("Ивановы Рассказы", 2);

        Console.WriteLine($"\nСтоимость склада: {manager.GetTotalInventoryValue()} ₽");

        Console.WriteLine("\nНизкий остаток (порог 5):");
        foreach (var item in manager.GetLowStockItems(5))
            Console.WriteLine($"  {item.Name} — {item.Quantity} шт.");

        Console.WriteLine("\nПо категориям:");
        foreach (var group in manager.GetItemsByCategory())
            Console.WriteLine($"  {group.Key}: {string.Join(", ", group.Select(i => i.Name))}");

        Console.WriteLine("\nТоп-2 категории по стоимости:");
        foreach (var line in manager.GetTopCategoriesByValue(2))
            Console.WriteLine($"  {line}");
    }
}


