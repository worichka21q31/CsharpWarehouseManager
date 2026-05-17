using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class Book : IInventoryItem
    {
        public string Name { get; }
        public decimal Price { get; }
        public int Quantity { get; set; }
        public CategoryInfo Category { get; }
        public string Author { get; } 
        public Book(string name, string author, decimal price, int quantity, CategoryInfo category)
        {
            Name = name;
            Author = author;
            Price = price;
            Quantity = quantity;
            Category = category;
        }

        public override string ToString() =>
            $"Book: «{Name}» / {Author} | {Category} | Цена: {Price}₽ | Остаток: {Quantity}";
    }
}
