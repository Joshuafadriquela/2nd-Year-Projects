using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Techno
{
    public class Sale
    {
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public double Total { get; set; }
        public DateTime Time { get; set; }
    }

    public static class SalesStore
    {
        public static BindingList<Sale> SalesList { get; } = new BindingList<Sale>();
    }
}
