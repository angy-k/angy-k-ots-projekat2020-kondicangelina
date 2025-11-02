using EShoppy.Finantial_Module.Interfaces;
using System;
using System.Collections.Generic;

namespace EShoppy.Finantial_Module
{
    public class Bank : IBank
    {
        public Guid ID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public List<ICredit> ListOfCredits { get; set; }
        public string AccountPreffix { get; set; }
        public List<IAccount> ListOfAccounts { get; set; }
        public double MinimumCreditAmount { get; set; }
        public double MaximumCreditAmount { get; set; }
        public int MaximumCreditYear { get; set; }

        public Bank(string name, string address, string accountPreffix, double minimumCreditAmount, double maximumCreditAmount, int maximumCreditYear)
        {
            ID = Guid.NewGuid();
            Name = name;
            Address = address;
            AccountPreffix = accountPreffix;
            MinimumCreditAmount = minimumCreditAmount;
            MaximumCreditAmount = maximumCreditAmount;
            MaximumCreditYear = maximumCreditYear;
            ListOfCredits = new List<ICredit>();
            ListOfAccounts = new List<IAccount>();
        }
    }
}
