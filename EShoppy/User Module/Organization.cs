using EShoppy.User_Module.Interfaces;
using EShoppy.Finantial_Module.Interfaces;
using EShoppy.Transactional_Module.Interfaces;
using System;
using System.Collections.Generic;

namespace EShoppy.User_Module
{
    public class Organization : IOrganization
    {
        public Guid ID { get; set; }
        public List<ITransaction> ListOfBuyingTransaction { get; set; }
        public List<ITransaction> ListOfSellingTransaction { get; set; }
        public List<IAccount> ListOfAccounts { get; set; }
        public string Name { get; set; }
        public string PIB { get; set; }
        public string Place { get; set; }
        public DateTime DateOfEst { get; set; }

        public Organization(string name, string pib, string place, DateTime dateOfEst)
        {
            ID = Guid.NewGuid();
            Name = name;
            PIB = pib;
            Place = place;
            DateOfEst = dateOfEst;
            ListOfBuyingTransaction = new List<ITransaction>();
            ListOfSellingTransaction = new List<ITransaction>();
            ListOfAccounts = new List<IAccount>();
        }

        public Organization(string name, string pib, string place, DateTime dateOfEst, List<IAccount> accounts)
            : this(name, pib, place, dateOfEst)
        {
            ListOfAccounts = accounts ?? new List<IAccount>();
        }
    }
}
