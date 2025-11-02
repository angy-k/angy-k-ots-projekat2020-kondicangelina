using EShoppy.Logistic_Module.Interfaces;
using System.Collections.Generic;

namespace EShoppy.Sale_Module
{
    public class ShoppingOffers
    {
        public List<IOffer> ListOffers { get; set; }

        public ShoppingOffers()
        {
            ListOffers = new List<IOffer>();
        }
    }
}
