using EShoppy.Finantial_Module.Interfaces;
using System;

namespace EShoppy.Finantial_Module
{
    public class Account : IAccount
    {
        public Guid ID { get; set; }
        public string AccountNumber { get; set; }
        public IBank Bank { get; set; }
        public double Balance { get; set; }
        public double CreditPayment { get; set; }
        public bool CreditAvailable { get; set; }

        public Account(string accountNumber, IBank bank, double balance = 0.0, double creditPayment = 0.0, bool creditAvailable = false)
        {
            ID = Guid.NewGuid();
            AccountNumber = accountNumber;
            Bank = bank;
            Balance = balance;
            CreditPayment = creditPayment;
            CreditAvailable = creditAvailable;
        }
    }
}
