using System;
using System.Collections.Generic;
using System.Text;

public delegate void LowStockAlertHandler(string itemName, int currentQuantity);

namespace ConsoleApp4
{
    public class WarehouseManager<T> where T : class, IInventoryItem
    {
        private readonly Dictionary<string, T> _items = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);

        public event LowStockAlertHandler? OnLowStock;

        private const int LowStockThreshold = 5;
        public void Add(T item)
        {
            _items[item.Name] = item;
        }

        public void Remove(string name)
        {
            _items.Remove(name);
        }
        public void UpdateQuantity(string name, int newQuantity)
        {
            if (!_items.TryGetValue(name, out T? item))
            {
                Console.WriteLine($"Товар «{name}» не найден.");
                return; 
            }
            item.Quantity = newQuantity;
            if (newQuantity <= 5)
            {
                OnLowStock?.Invoke(name, newQuantity);
            }
        }


        public IEnumerable<T> GetAll()
        {
            return _items.Values;
        }

        public IEnumerable<T> GetLowStockItems(int threshold)
        {
            return _items.Values
                         .Where(i => i.Quantity <= threshold)
                         .OrderBy(i => i.Name);
        }

        public IEnumerable<IGrouping<string, T>> GetItemsByCategory()
        {
            return _items.Values
                         .GroupBy(i => i.Category.Name);
        }

        public decimal GetTotalInventoryValue()
        {
            return _items.Values
                         .Sum(i => i.Price * i.Quantity);
        }

        public IEnumerable<string> GetTopCategoriesByValue(int count)
        {
            return _items.Values
                         .GroupBy(i => i.Category.Name)
                         .Select(g => new { Category = g.Key, TotalValue = g.Sum(i => i.Price * i.Quantity) })
                         .OrderByDescending(x => x.TotalValue)
                         .Take(count)
                         .Select(x => $"{x.Category} — {x.TotalValue}");
        }
    }

}
