using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public readonly struct CategoryInfo
    {
        public string Name { get; }
        public string Code { get; }

        public CategoryInfo(string name, string code)
        {
            Name = name;
            Code = code;
        }

        public override string ToString() => $"[{Code}] {Name}";
    }
}
