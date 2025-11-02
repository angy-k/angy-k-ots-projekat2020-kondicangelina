using EShoppy.Logistic_Module.Interfaces;
using System;

namespace EShoppy.Sale_Module
{
    public class Transport : ITransport
    {
        public Guid ID { get; set; }
        public string Description { get; set; }
        public double Coef { get; set; } // Must be between 1.0 and 1.5

        public Transport(string description, double coef)
        {
            ID = Guid.NewGuid();
            Description = description;
            
            // Validate coefficient is between 1.0 and 1.5
            if (coef < 1.0 || coef > 1.5)
            {
                throw new ArgumentException("Transport coefficient must be between 1.0 and 1.5");
            }
            
            Coef = coef;
        }
    }
}
