using NUnit.Framework;
using NSubstitute;
using EShoppy.Finantial_Module;
using EShoppy.Finantial_Module.Interfaces;
using System;

namespace EBazaar.UnitTests.FinancialModuleTests
{
    [TestFixture]
    public class AccountTests
    {
        private IBank _mockBank;

        [SetUp]
        public void Setup()
        {
            _mockBank = Substitute.For<IBank>();
            _mockBank.ID.Returns(Guid.NewGuid());
            _mockBank.Name.Returns("Test Bank");
        }

        [Test]
        public void Account_DefaultConstructor_SetsDefaultValues()
        {
            // Arrange
            string accountNumber = "123456789";

            // Act
            var account = new Account(accountNumber, _mockBank);

            // Assert
            Assert.That(account.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(account.AccountNumber, Is.EqualTo(accountNumber));
            Assert.That(account.Bank, Is.EqualTo(_mockBank));
            Assert.That(account.Balance, Is.EqualTo(0.0));
            Assert.That(account.CreditPayment, Is.EqualTo(0.0));
            Assert.That(account.CreditAvailable, Is.False);
        }

        [Test]
        public void Account_FullConstructor_SetsAllValues()
        {
            // Arrange
            string accountNumber = "123456789";
            double balance = 1000.0;
            double creditPayment = 500.0;
            bool creditAvailable = true;

            // Act
            var account = new Account(accountNumber, _mockBank, balance, creditPayment, creditAvailable);

            // Assert
            Assert.That(account.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(account.AccountNumber, Is.EqualTo(accountNumber));
            Assert.That(account.Bank, Is.EqualTo(_mockBank));
            Assert.That(account.Balance, Is.EqualTo(balance));
            Assert.That(account.CreditPayment, Is.EqualTo(creditPayment));
            Assert.That(account.CreditAvailable, Is.EqualTo(creditAvailable));
        }

        [TestCase("123456789", 0.0, 0.0, false)]
        [TestCase("987654321", 5000.0, 1000.0, true)]
        [TestCase("111222333", 10000.0, 0.0, true)]
        [TestCase("444555666", 0.0, 2000.0, false)]
        public void Account_ParametrizedCreation_ValidProperties(string accountNumber, double balance, double creditPayment, bool creditAvailable)
        {
            // Act
            var account = new Account(accountNumber, _mockBank, balance, creditPayment, creditAvailable);

            // Assert
            Assert.That(account.AccountNumber, Is.EqualTo(accountNumber));
            Assert.That(account.Balance, Is.EqualTo(balance));
            Assert.That(account.CreditPayment, Is.EqualTo(creditPayment));
            Assert.That(account.CreditAvailable, Is.EqualTo(creditAvailable));
            Assert.That(account.Bank, Is.EqualTo(_mockBank));
        }

        [Test]
        public void Account_UniqueIDs_Generated()
        {
            // Arrange & Act
            var account1 = new Account("123456", _mockBank);
            var account2 = new Account("654321", _mockBank);

            // Assert
            Assert.That(account1.ID, Is.Not.EqualTo(account2.ID));
        }

        [Test]
        public void Account_PropertyModification_UpdatesCorrectly()
        {
            // Arrange
            var account = new Account("123456", _mockBank, 1000.0);

            // Act
            account.Balance = 2000.0;
            account.CreditPayment = 500.0;
            account.CreditAvailable = true;

            // Assert
            Assert.That(account.Balance, Is.EqualTo(2000.0));
            Assert.That(account.CreditPayment, Is.EqualTo(500.0));
            Assert.That(account.CreditAvailable, Is.True);
        }
    }
}
