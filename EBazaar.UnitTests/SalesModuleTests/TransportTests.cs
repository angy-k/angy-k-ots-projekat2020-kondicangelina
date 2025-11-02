using NUnit.Framework;
using EShoppy.Sale_Module;
using System;

namespace EBazaar.UnitTests.SalesModuleTests
{
    [TestFixture]
    public class TransportTests
    {
        [Test]
        public void Transport_ValidCoefficient_CreatesSuccessfully()
        {
            // Arrange
            string description = "Standard shipping";
            double coef = 1.2;

            // Act
            var transport = new Transport(description, coef);

            // Assert
            Assert.That(transport.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(transport.Description, Is.EqualTo(description));
            Assert.That(transport.Coef, Is.EqualTo(coef));
        }

        [TestCase("Express shipping", 1.0)]
        [TestCase("Standard shipping", 1.2)]
        [TestCase("Premium shipping", 1.5)]
        [TestCase("Economy shipping", 1.1)]
        public void Transport_ParametrizedValidCoefficients_CreatesSuccessfully(string description, double coef)
        {
            // Act
            var transport = new Transport(description, coef);

            // Assert
            Assert.That(transport.Description, Is.EqualTo(description));
            Assert.That(transport.Coef, Is.EqualTo(coef));
            Assert.That(transport.Coef, Is.GreaterThanOrEqualTo(1.0));
            Assert.That(transport.Coef, Is.LessThanOrEqualTo(1.5));
        }

        [TestCase(0.5)]
        [TestCase(0.9)]
        [TestCase(1.6)]
        [TestCase(2.0)]
        public void Transport_InvalidCoefficient_ThrowsException(double invalidCoef)
        {
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => 
                new Transport("Test shipping", invalidCoef));
            
            Assert.That(ex.Message, Does.Contain("Transport coefficient must be between 1.0 and 1.5"));
        }

        [Test]
        public void Transport_BoundaryValues_ValidCoefficients()
        {
            // Act & Assert - Should not throw
            var minTransport = new Transport("Min coefficient", 1.0);
            var maxTransport = new Transport("Max coefficient", 1.5);

            Assert.That(minTransport.Coef, Is.EqualTo(1.0));
            Assert.That(maxTransport.Coef, Is.EqualTo(1.5));
        }

        [Test]
        public void Transport_UniqueIDs_Generated()
        {
            // Arrange & Act
            var transport1 = new Transport("Transport 1", 1.1);
            var transport2 = new Transport("Transport 2", 1.2);

            // Assert
            Assert.That(transport1.ID, Is.Not.EqualTo(transport2.ID));
        }

        [Test]
        public void Transport_PropertyModification_UpdatesCorrectly()
        {
            // Arrange
            var transport = new Transport("Original", 1.2);

            // Act
            transport.Description = "Modified";
            transport.Coef = 1.3;

            // Assert
            Assert.That(transport.Description, Is.EqualTo("Modified"));
            Assert.That(transport.Coef, Is.EqualTo(1.3));
        }

        [Test]
        public void Transport_EdgeCaseCoefficients_ValidBehavior()
        {
            // Test very close to boundaries
            var transport1 = new Transport("Almost min", 1.001);
            var transport2 = new Transport("Almost max", 1.499);

            Assert.That(transport1.Coef, Is.EqualTo(1.001));
            Assert.That(transport2.Coef, Is.EqualTo(1.499));
        }
    }
}
