using EShoppy.Finantial_Module.Interfaces;
using System;

namespace EShoppy.Finantial_Module
{
    public class Credit : ICredit
    {
        public Guid ID { get; set; }
        public string Name { get; set; }
        public double Interest { get; set; }
        public ICurrency Currency { get; set; }
        public IBank Bank { get; set; }
        public int MinimumYear { get; set; }

        public Credit(string name, double interest, ICurrency currency, IBank bank, int minimumYear)
        {
            ID = Guid.NewGuid();
            Name = name;
            Interest = interest;
            Currency = currency;
            Bank = bank;
            MinimumYear = minimumYear;
        }
    }
}
