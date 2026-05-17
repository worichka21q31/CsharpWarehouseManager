using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class HardwarePart : IInventoryItem
    {
        public string Name { get; }
        public decimal Price { get; }
        public int Quantity { get; set; }
        public CategoryInfo Category { get; }
        public string PartNumber { get; } 

        public HardwarePart(string name, string partNumber, decimal price, int quantity, CategoryInfo category)
        {
            Name = name;
            PartNumber = partNumber;
            Price = price;
            Quantity = quantity;
            Category = category;
        }

        public override string ToString() =>
            $"HardwarePart: {Name} (#{PartNumber}) | {Category} | Цена: {Price:C} | Остаток: {Quantity}";
    }
}
