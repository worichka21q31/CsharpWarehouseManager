using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public interface IInventoryItem
    {
        string Name { get; }
        decimal Price { get; }
        int Quantity { get; set; }
        CategoryInfo Category { get; }
    }

}
