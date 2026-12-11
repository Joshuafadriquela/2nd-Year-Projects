using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;

namespace Techno
{
    public class Product
    {
        public string ProductName { get; set; } = "";
        public double Price { get; set; }
        public int Quantity { get; set; }
        // Shared product list used by forms
        public static BindingList<Product> Products { get; } = new BindingList<Product>();
    }
}
