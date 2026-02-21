using System;
using System.Collections.Generic;
using System.Text;

namespace ACH.LunchOrder2._0.UI
{
    using System.Collections.Generic;
    using System.Linq;

    namespace ACH.LunchOrder2.BL
    {
        public class LunchOrder
        {
            private List<MenuItem> selectedItems;
            private const double TAX_RATE = 0.0775;

            public LunchOrder()
            {
                selectedItems = new List<MenuItem>();
            }

            public void AddItem(MenuItem item)
            {
                selectedItems.Add(item);
            }

            public double CalculateSubtotal()
            {
                return selectedItems.Sum(i => i.Price);
            }

            public double CalculateTax()
            {
                return CalculateSubtotal() * TAX_RATE;
            }

            public double CalculateTotal()
            {
                return CalculateSubtotal() + CalculateTax();
            }
        }
    }
}

