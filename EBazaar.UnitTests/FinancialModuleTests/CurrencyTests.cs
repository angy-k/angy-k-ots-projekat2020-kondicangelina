using NUnit.Framework;
using EShoppy.Finantial_Module;
using EShoppy.Finantial_Module.Interfaces;
using System;

namespace EBazaar.UnitTests.FinancialModuleTests
{
    [TestFixture]
    public class CurrencyTests
    {
        [Test]
        public void Euro_Creation_ValidProperties()
        {
            // Arrange & Act
            var euro = new Euro();

            // Assert
            Assert.That(euro.Name, Is.EqualTo("Euro"));
            Assert.That(euro.Code, Is.EqualTo("EUR"));
            Assert.That(euro.Value, Is.EqualTo(117.0));
            Assert.That(euro.ID, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void Dollar_Creation_ValidProperties()
        {
            // Arrange & Act
            var dollar = new Dollar();

            // Assert
            Assert.That(dollar.Name, Is.EqualTo("US Dollar"));
            Assert.That(dollar.Code, Is.EqualTo("USD"));
            Assert.That(dollar.Value, Is.EqualTo(110.0));
            Assert.That(dollar.ID, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void AustralianDollar_Creation_ValidProperties()
        {
            // Arrange & Act
            var aud = new AustralianDollar();

            // Assert
            Assert.That(aud.Name, Is.EqualTo("Australian Dollar"));
            Assert.That(aud.Code, Is.EqualTo("AUD"));
            Assert.That(aud.Value, Is.EqualTo(72.0));
            Assert.That(aud.ID, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void KuwaitiDinar_Creation_ValidProperties()
        {
            // Arrange & Act
            var kwd = new KuwaitiDinar();

            // Assert
            Assert.That(kwd.Name, Is.EqualTo("Kuwaiti Dinar"));
            Assert.That(kwd.Code, Is.EqualTo("KWD"));
            Assert.That(kwd.Value, Is.EqualTo(360.0));
            Assert.That(kwd.ID, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void SerbianDinar_Creation_ValidProperties()
        {
            // Arrange & Act
            var rsd = new SerbianDinar();

            // Assert
            Assert.That(rsd.Name, Is.EqualTo("Serbian Dinar"));
            Assert.That(rsd.Code, Is.EqualTo("RSD"));
            Assert.That(rsd.Value, Is.EqualTo(1.0));
            Assert.That(rsd.ID, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void Currency_UniqueIDs_Generated()
        {
            // Arrange & Act
            var euro1 = new Euro();
            var euro2 = new Euro();

            // Assert
            Assert.That(euro1.ID, Is.Not.EqualTo(euro2.ID));
        }

        // Parametrized test for all currencies
        [TestCase(typeof(Euro), "Euro", "EUR", 117.0)]
        [TestCase(typeof(Dollar), "US Dollar", "USD", 110.0)]
        [TestCase(typeof(AustralianDollar), "Australian Dollar", "AUD", 72.0)]
        [TestCase(typeof(KuwaitiDinar), "Kuwaiti Dinar", "KWD", 360.0)]
        [TestCase(typeof(SerbianDinar), "Serbian Dinar", "RSD", 1.0)]
        public void Currency_ParametrizedCreation_ValidProperties(Type currencyType, string expectedName, string expectedCode, double expectedValue)
        {
            // Arrange & Act
            var currency = (ICurrency)Activator.CreateInstance(currencyType);

            // Assert
            Assert.That(currency.Name, Is.EqualTo(expectedName));
            Assert.That(currency.Code, Is.EqualTo(expectedCode));
            Assert.That(currency.Value, Is.EqualTo(expectedValue));
            Assert.That(currency.ID, Is.Not.EqualTo(Guid.Empty));
        }
    }
}
