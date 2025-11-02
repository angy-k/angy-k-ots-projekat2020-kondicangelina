using NUnit.Framework;
using EShoppy.Sale_Module;
using EShoppy.Logistic_Module.Interfaces;
using System;

namespace EBazaar.UnitTests.SalesModuleTests
{
    [TestFixture]
    public class ProductTests
    {
        [Test]
        public void Product_Creation_ValidProperties()
        {
            // Arrange
            string name = "Laptop";
            string description = "Gaming laptop";
            double price = 1500.0;
            int state = 0; // new

            // Act
            var product = new Product(name, description, price, state);

            // Assert
            Assert.That(product.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(product.Name, Is.EqualTo(name));
            Assert.That(product.Description, Is.EqualTo(description));
            Assert.That(product.Price, Is.EqualTo(price));
            Assert.That(product.State, Is.EqualTo(state));
        }

        [TestCase("Phone", "Smartphone", 800.0, 0)]
        [TestCase("Tablet", "Used tablet", 300.0, 1)]
        [TestCase("Monitor", "4K Monitor", 400.0, 0)]
        [TestCase("Keyboard", "Mechanical keyboard", 150.0, 1)]
        public void Product_ParametrizedCreation_ValidProperties(string name, string description, double price, int state)
        {
            // Act
            var product = new Product(name, description, price, state);

            // Assert
            Assert.That(product.Name, Is.EqualTo(name));
            Assert.That(product.Description, Is.EqualTo(description));
            Assert.That(product.Price, Is.EqualTo(price));
            Assert.That(product.State, Is.EqualTo(state));
            Assert.That(product.ID, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void Product_UniqueIDs_Generated()
        {
            // Arrange & Act
            var product1 = new Product("Item1", "Description1", 100.0, 0);
            var product2 = new Product("Item2", "Description2", 200.0, 1);

            // Assert
            Assert.That(product1.ID, Is.Not.EqualTo(product2.ID));
        }

        [Test]
        public void Product_StateValues_ValidRange()
        {
            // Arrange & Act
            var newProduct = new Product("New Item", "Brand new", 100.0, 0);
            var usedProduct = new Product("Used Item", "Second hand", 80.0, 1);

            // Assert
            Assert.That(newProduct.State, Is.EqualTo(0));
            Assert.That(usedProduct.State, Is.EqualTo(1));
        }

        [Test]
        public void Product_PropertyModification_UpdatesCorrectly()
        {
            // Arrange
            var product = new Product("Original", "Original description", 100.0, 0);

            // Act
            product.Name = "Modified";
            product.Description = "Modified description";
            product.Price = 150.0;
            product.State = 1;

            // Assert
            Assert.That(product.Name, Is.EqualTo("Modified"));
            Assert.That(product.Description, Is.EqualTo("Modified description"));
            Assert.That(product.Price, Is.EqualTo(150.0));
            Assert.That(product.State, Is.EqualTo(1));
        }

        [TestCase(0.01)]
        [TestCase(100.0)]
        [TestCase(1000.0)]
        [TestCase(10000.0)]
        public void Product_PriceRange_ValidValues(double price)
        {
            // Act
            var product = new Product("Test Product", "Test", price, 0);

            // Assert
            Assert.That(product.Price, Is.EqualTo(price));
            Assert.That(product.Price, Is.GreaterThan(0));
        }
    }
}
