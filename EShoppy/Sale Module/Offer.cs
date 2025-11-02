using EShoppy.Logistic_Module.Interfaces;
using EShoppy.User_Module.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EShoppy.Sale_Module
{
    public class Offer : IOffer
    {
        public Guid ID { get; set; }
        public IClient Client { get; set; }
        public List<IProduct> ListOfProducts { get; set; }
        public double Price { get; set; }
        public DateTime SubmitionDate { get; set; }
        public List<ITransport> ListOfTransports { get; set; }

        public Offer(IClient client, List<IProduct> products, List<ITransport> transports)
        {
            ID = Guid.NewGuid();
            Client = client;
            ListOfProducts = products ?? new List<IProduct>();
            ListOfTransports = transports ?? new List<ITransport>();
            SubmitionDate = DateTime.Now;
            
            // Calculate price as sum of all product prices
            Price = ListOfProducts.Sum(p => p.Price);
        }

        public Offer(IClient client, List<IProduct> products, List<ITransport> transports, double customPrice)
        {
            ID = Guid.NewGuid();
            Client = client;
            ListOfProducts = products ?? new List<IProduct>();
            ListOfTransports = transports ?? new List<ITransport>();
            SubmitionDate = DateTime.Now;
            Price = customPrice;
        }
    }
}
