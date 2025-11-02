using EShoppy.Transactional_Module.Interfaces;
using EShoppy.User_Module.Interfaces;
using EShoppy.Logistic_Module.Interfaces;
using System;

namespace EShoppy.Transactional_Module
{
    public class Transaction : ITransaction
    {
        public Guid ID { get; set; }
        public IClient Customer { get; set; }
        public IOffer Offer { get; set; }
        public ITransactionType TransactionType { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; }
        public DateTime Date { get; set; }
        public int Rating { get; set; }

        public Transaction(IClient customer, IOffer offer, ITransactionType transactionType, double price, double discount, int rating)
        {
            ID = Guid.NewGuid();
            Customer = customer;
            Offer = offer;
            TransactionType = transactionType;
            Price = price;
            Discount = discount;
            Date = DateTime.Now;
            Rating = rating;
        }
    }
}
