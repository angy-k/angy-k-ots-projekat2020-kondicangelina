using EShoppy.Logistic_Module.Interfaces;
using System;

namespace EShoppy.Sale_Module
{
    public class Product : IProduct
    {
        public Guid ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int State { get; set; } // 0 = new, 1 = used

        public Product(string name, string description, double price, int state)
        {
            ID = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
            State = state;
        }
    }
}
