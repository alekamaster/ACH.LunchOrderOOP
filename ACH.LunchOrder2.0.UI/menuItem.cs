using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ACH.LunchOrder2._0.UI
{
    namespace ACH.LunchOrder2.BL
    {
        public class MenuItem
        {
            public string Name { get; set; }
            public double Price { get; set; }

            public MenuItem(string name, double price)
            {
                Name = name;
                Price = price;
            }
            public override string ToString()
            {
                return $"{Name} (${Price:c})";
            }
        }
    }
}
