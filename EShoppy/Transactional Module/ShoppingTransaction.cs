using EShoppy.Transactional_Module.Interfaces;
using System.Collections.Generic;

namespace EShoppy.Transactional_Module
{
    public class ShoppingTransaction
    {
        public List<ITransaction> ListOfTransactions { get; set; }

        public ShoppingTransaction()
        {
            ListOfTransactions = new List<ITransaction>();
        }
    }
}
