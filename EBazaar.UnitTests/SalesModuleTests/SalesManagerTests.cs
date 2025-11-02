using NUnit.Framework;
using NSubstitute;
using EShoppy.Sale_Module;
using EShoppy.Logistic_Module.Interfaces;
using EShoppy.User_Module.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EBazaar.UnitTests.SalesModuleTests
{
    [TestFixture]
    public class SalesManagerTests
    {
        private SalesManager _salesManager;
        private IClient _mockClient;

        [SetUp]
        public void Setup()
        {
            _salesManager = new SalesManager();
            _mockClient = Substitute.For<IClient>();
            _mockClient.ID.Returns(Guid.NewGuid());
        }

        [Test]
        public void CreateProduct_ValidInput_Success()
        {
            // Arrange
            string name = "Laptop";
            string description = "Gaming laptop";
            int state = 0;
            double price = 1500.0;

            // Act
            _salesManager.CreateProduct(name, description, state, price);

            // Assert
            var products = _salesManager.GetAllProducts();
            Assert.That(products.Count, Is.EqualTo(1));
            var product = products.First();
            Assert.That(product.Name, Is.EqualTo(name));
            Assert.That(product.Description, Is.EqualTo(description));
            Assert.That(product.State, Is.EqualTo(state));
            Assert.That(product.Price, Is.EqualTo(price));
        }

        [TestCase("Phone", "Smartphone", 0, 800.0)]
        [TestCase("Tablet", "Used tablet", 1, 300.0)]
        [TestCase("Monitor", "4K Monitor", 0, 400.0)]
        public void CreateProduct_ParametrizedInput_Success(string name, string description, int state, double price)
        {
            // Act
            _salesManager.CreateProduct(name, description, state, price);

            // Assert
            var products = _salesManager.GetAllProducts();
            Assert.That(products.Count, Is.EqualTo(1));
            var product = products.First();
            Assert.That(product.Name, Is.EqualTo(name));
            Assert.That(product.Description, Is.EqualTo(description));
            Assert.That(product.State, Is.EqualTo(state));
            Assert.That(product.Price, Is.EqualTo(price));
        }

        [Test]
        public void CreateOffer_ValidInput_Success()
        {
            // Arrange
            var products = new List<IProduct>
            {
                new Product("Laptop", "Gaming laptop", 1500.0, 0),
                new Product("Mouse", "Gaming mouse", 50.0, 0)
            };
            var transports = new List<ITransport>
            {
                new Transport("Standard", 1.2)
            };

            // Act
            _salesManager.CreateOffer(_mockClient, products, transports);

            // Assert
            var offers = _salesManager.GetAllOffers();
            Assert.That(offers.Count, Is.EqualTo(1));
            var offer = offers.First();
            Assert.That(offer.Client, Is.EqualTo(_mockClient));
            Assert.That(offer.ListOfProducts.Count, Is.EqualTo(2));
            Assert.That(offer.ListOfTransports.Count, Is.EqualTo(1));
            Assert.That(offer.Price, Is.EqualTo(1550.0)); // Sum of product prices
        }

        [Test]
        public void GetOffersByTransportID_ValidTransport_ReturnsMatchingOffers()
        {
            // Arrange
            var transport1 = new Transport("Standard", 1.2);
            var transport2 = new Transport("Express", 1.4);
            var products = new List<IProduct> { new Product("Test", "Test", 100.0, 0) };

            _salesManager.CreateOffer(_mockClient, products, new List<ITransport> { transport1 });
            _salesManager.CreateOffer(_mockClient, products, new List<ITransport> { transport2 });
            _salesManager.CreateOffer(_mockClient, products, new List<ITransport> { transport1, transport2 });

            // Act
            var offersWithTransport1 = _salesManager.GetOffersByTransportID(transport1.ID);

            // Assert
            Assert.That(offersWithTransport1.Count, Is.EqualTo(2)); // First and third offers
        }

        [Test]
        public void GetOffersByProductID_ValidProduct_ReturnsMatchingOffers()
        {
            // Arrange
            var product1 = new Product("Laptop", "Gaming", 1500.0, 0);
            var product2 = new Product("Mouse", "Gaming", 50.0, 0);
            var transport = new Transport("Standard", 1.2);

            _salesManager.CreateOffer(_mockClient, new List<IProduct> { product1 }, new List<ITransport> { transport });
            _salesManager.CreateOffer(_mockClient, new List<IProduct> { product2 }, new List<ITransport> { transport });
            _salesManager.CreateOffer(_mockClient, new List<IProduct> { product1, product2 }, new List<ITransport> { transport });

            // Act
            var offersWithProduct1 = _salesManager.GetOffersByProductID(product1.ID);

            // Assert
            Assert.That(offersWithProduct1.Count, Is.EqualTo(2)); // First and third offers
        }

        [Test]
        public void GetLowestOffer_MultipleOffers_ReturnsLowestPrice()
        {
            // Arrange
            var transport = new Transport("Standard", 1.2);
            var expensiveProducts = new List<IProduct> { new Product("Expensive", "Expensive item", 2000.0, 0) };
            var cheapProducts = new List<IProduct> { new Product("Cheap", "Cheap item", 100.0, 0) };
            var mediumProducts = new List<IProduct> { new Product("Medium", "Medium item", 500.0, 0) };

            _salesManager.CreateOffer(_mockClient, expensiveProducts, new List<ITransport> { transport });
            _salesManager.CreateOffer(_mockClient, cheapProducts, new List<ITransport> { transport });
            _salesManager.CreateOffer(_mockClient, mediumProducts, new List<ITransport> { transport });

            var allOffers = _salesManager.GetAllOffers();

            // Act
            var lowestOffer = _salesManager.GetLowestOffer(allOffers);

            // Assert
            Assert.That(lowestOffer, Is.Not.Null);
            Assert.That(lowestOffer.Price, Is.EqualTo(100.0));
        }

        [Test]
        public void GetLowestOffer_EmptyList_ReturnsNull()
        {
            // Arrange
            var emptyOffers = new List<IOffer>();

            // Act
            var result = _salesManager.GetLowestOffer(emptyOffers);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void GetTransportCost_ValidInput_ReturnsCorrectCost()
        {
            // Arrange
            var products = new List<IProduct> { new Product("Test", "Test", 1000.0, 0) };
            var transport = new Transport("Standard", 1.3);
            _salesManager.CreateOffer(_mockClient, products, new List<ITransport> { transport });
            var offer = _salesManager.GetAllOffers().First();

            // Act
            var transportCost = _salesManager.GetTransportCost(offer, transport);

            // Assert
            Assert.That(transportCost, Is.EqualTo(1300.0)); // 1000 * 1.3
        }

        [TestCase(1000.0, 1.0, 1000.0)]
        [TestCase(500.0, 1.2, 600.0)]
        [TestCase(200.0, 1.5, 300.0)]
        public void GetTransportCost_ParametrizedInput_ReturnsCorrectCost(double offerPrice, double coef, double expectedCost)
        {
            // Arrange
            var products = new List<IProduct> { new Product("Test", "Test", offerPrice, 0) };
            var transport = new Transport("Test", coef);
            _salesManager.CreateOffer(_mockClient, products, new List<ITransport> { transport });
            var offer = _salesManager.GetAllOffers().First();

            // Act
            var transportCost = _salesManager.GetTransportCost(offer, transport);

            // Assert
            Assert.That(transportCost, Is.EqualTo(expectedCost));
        }

        [Test]
        public void UpdateOffer_PriceOnly_UpdatesPrice()
        {
            // Arrange
            var products = new List<IProduct> { new Product("Test", "Test", 100.0, 0) };
            var transport = new Transport("Standard", 1.2);
            _salesManager.CreateOffer(_mockClient, products, new List<ITransport> { transport });
            var offer = _salesManager.GetAllOffers().First();
            double newPrice = 200.0;

            // Act
            _salesManager.UpdateOffer(offer, newPrice, null, null, null);

            // Assert
            Assert.That(offer.Price, Is.EqualTo(newPrice));
        }

        [Test]
        public void UpdateOffer_ProductsOnly_UpdatesPriceFromProducts()
        {
            // Arrange
            var originalProducts = new List<IProduct> { new Product("Original", "Original", 100.0, 0) };
            var transport = new Transport("Standard", 1.2);
            _salesManager.CreateOffer(_mockClient, originalProducts, new List<ITransport> { transport });
            var offer = _salesManager.GetAllOffers().First();

            var newProducts = new List<IProduct> 
            { 
                new Product("New1", "New1", 150.0, 0),
                new Product("New2", "New2", 250.0, 0)
            };

            // Act
            _salesManager.UpdateOffer(offer, null, newProducts, null, null);

            // Assert
            Assert.That(offer.ListOfProducts.Count, Is.EqualTo(2));
            Assert.That(offer.Price, Is.EqualTo(400.0)); // 150 + 250
        }
    }
}
