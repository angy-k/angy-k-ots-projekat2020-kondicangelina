using EShoppy.User_Module.Interfaces;
using System.Collections.Generic;

namespace EShoppy.User_Module
{
    public class ShoppingClient
    {
        public List<IClient> ListOfClients { get; set; }

        public ShoppingClient()
        {
            ListOfClients = new List<IClient>();
        }
    }
}
