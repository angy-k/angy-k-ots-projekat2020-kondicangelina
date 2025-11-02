using EShoppy.Logistic_Module.Interfaces;
using EShoppy.Sale_Module.Interfaces;
using EShoppy.User_Module.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EShoppy.Sale_Module
{
    public class SalesManager : ISalesManager
    {
        private List<IProduct> _products;
        private ShoppingOffers _shoppingOffers;

        public SalesManager()
        {
            _products = new List<IProduct>();
            _shoppingOffers = new ShoppingOffers();
        }

        public void CreateProduct(string name, string description, int state, double price)
        {
            var product = new Product(name, description, price, state);
            _products.Add(product);
        }

        public void CreateOffer(IClient client, List<IProduct> products, List<ITransport> transports)
        {
            var offer = new Offer(client, products, transports);
            _shoppingOffers.ListOffers.Add(offer);
        }

        public List<IOffer> GetOffersByTransportID(Guid transportID)
        {
            return _shoppingOffers.ListOffers
                .Where(offer => offer.ListOfTransports.Any(t => t.ID == transportID))
                .ToList();
        }

        public List<IOffer> GetOffersByProductID(Guid productID)
        {
            return _shoppingOffers.ListOffers
                .Where(offer => offer.ListOfProducts.Any(p => p.ID == productID))
                .ToList();
        }

        public IOffer GetLowestOffer(List<IOffer> offers)
        {
            if (offers == null || !offers.Any())
                return null;

            return offers.OrderBy(o => o.Price).First();
        }

        public double GetTransportCost(IOffer offer, ITransport transport)
        {
            if (offer == null || transport == null)
                return 0.0;

            // Transport cost = offer price × transport coefficient
            return offer.Price * transport.Coef;
        }

        public void UpdateOffer(IOffer offer, double? price, List<IProduct> products, List<ITransport> transports, IClient client)
        {
            if (offer == null)
                return;

            // Update only the provided parameters
            if (price.HasValue)
                offer.Price = price.Value;

            if (products != null)
            {
                offer.ListOfProducts = products;
                // If price wasn't explicitly set, recalculate from products
                if (!price.HasValue)
                    offer.Price = products.Sum(p => p.Price);
            }

            if (transports != null)
                offer.ListOfTransports = transports;

            if (client != null)
                offer.Client = client;
        }

        // Helper methods for accessing internal collections (useful for testing)
        public List<IProduct> GetAllProducts()
        {
            return _products.ToList();
        }

        public List<IOffer> GetAllOffers()
        {
            return _shoppingOffers.ListOffers.ToList();
        }

        public IProduct GetProductByID(Guid productID)
        {
            return _products.FirstOrDefault(p => p.ID == productID);
        }
    }
}
