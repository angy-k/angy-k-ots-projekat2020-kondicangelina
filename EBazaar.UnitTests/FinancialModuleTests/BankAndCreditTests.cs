using NUnit.Framework;
using NSubstitute;
using EShoppy.Finantial_Module;
using EShoppy.Finantial_Module.Interfaces;
using System;

namespace EBazaar.UnitTests.FinancialModuleTests
{
    [TestFixture]
    public class BankAndCreditTests
    {
        private IBank _mockBank;
        private ICurrency _mockCurrency;

        [SetUp]
        public void Setup()
        {
            _mockBank = Substitute.For<IBank>();
            _mockCurrency = Substitute.For<ICurrency>();
        }

        [Test]
        public void Bank_Creation_ValidProperties()
        {
            // Arrange
            string name = "Test Bank";
            string address = "123 Main St";
            string accountPrefix = "TB";
            double minCredit = 10000.0;
            double maxCredit = 1000000.0;
            int maxYear = 30;

            // Act
            var bank = new Bank(name, address, accountPrefix, minCredit, maxCredit, maxYear);

            // Assert
            Assert.That(bank.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(bank.Name, Is.EqualTo(name));
            Assert.That(bank.Address, Is.EqualTo(address));
            Assert.That(bank.AccountPreffix, Is.EqualTo(accountPrefix));
            Assert.That(bank.MinimumCreditAmount, Is.EqualTo(minCredit));
            Assert.That(bank.MaximumCreditAmount, Is.EqualTo(maxCredit));
            Assert.That(bank.MaximumCreditYear, Is.EqualTo(maxYear));
            Assert.That(bank.ListOfCredits, Is.Not.Null);
            Assert.That(bank.ListOfAccounts, Is.Not.Null);
        }

        [TestCase("Bank A", "Address A", "BA", 5000.0, 500000.0, 25)]
        [TestCase("Bank B", "Address B", "BB", 10000.0, 1000000.0, 30)]
        [TestCase("Bank C", "Address C", "BC", 15000.0, 2000000.0, 35)]
        public void Bank_ParametrizedCreation_ValidProperties(string name, string address, string prefix, double minCredit, double maxCredit, int maxYear)
        {
            // Act
            var bank = new Bank(name, address, prefix, minCredit, maxCredit, maxYear);

            // Assert
            Assert.That(bank.Name, Is.EqualTo(name));
            Assert.That(bank.Address, Is.EqualTo(address));
            Assert.That(bank.AccountPreffix, Is.EqualTo(prefix));
            Assert.That(bank.MinimumCreditAmount, Is.EqualTo(minCredit));
            Assert.That(bank.MaximumCreditAmount, Is.EqualTo(maxCredit));
            Assert.That(bank.MaximumCreditYear, Is.EqualTo(maxYear));
        }

        [Test]
        public void Credit_Creation_ValidProperties()
        {
            // Arrange
            string name = "Personal Loan";
            double interest = 0.05;
            int minYear = 1;

            // Act
            var credit = new Credit(name, interest, _mockCurrency, _mockBank, minYear);

            // Assert
            Assert.That(credit.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(credit.Name, Is.EqualTo(name));
            Assert.That(credit.Interest, Is.EqualTo(interest));
            Assert.That(credit.Currency, Is.EqualTo(_mockCurrency));
            Assert.That(credit.Bank, Is.EqualTo(_mockBank));
            Assert.That(credit.MinimumYear, Is.EqualTo(minYear));
        }

        [TestCase("Personal Loan", 0.05, 1)]
        [TestCase("Home Loan", 0.03, 5)]
        [TestCase("Car Loan", 0.07, 2)]
        [TestCase("Business Loan", 0.08, 3)]
        public void Credit_ParametrizedCreation_ValidProperties(string name, double interest, int minYear)
        {
            // Act
            var credit = new Credit(name, interest, _mockCurrency, _mockBank, minYear);

            // Assert
            Assert.That(credit.Name, Is.EqualTo(name));
            Assert.That(credit.Interest, Is.EqualTo(interest));
            Assert.That(credit.MinimumYear, Is.EqualTo(minYear));
            Assert.That(credit.Currency, Is.EqualTo(_mockCurrency));
            Assert.That(credit.Bank, Is.EqualTo(_mockBank));
        }

        [Test]
        public void Bank_UniqueIDs_Generated()
        {
            // Arrange & Act
            var bank1 = new Bank("Bank 1", "Address 1", "B1", 10000, 1000000, 30);
            var bank2 = new Bank("Bank 2", "Address 2", "B2", 10000, 1000000, 30);

            // Assert
            Assert.That(bank1.ID, Is.Not.EqualTo(bank2.ID));
        }

        [Test]
        public void Credit_UniqueIDs_Generated()
        {
            // Arrange & Act
            var credit1 = new Credit("Loan 1", 0.05, _mockCurrency, _mockBank, 1);
            var credit2 = new Credit("Loan 2", 0.06, _mockCurrency, _mockBank, 2);

            // Assert
            Assert.That(credit1.ID, Is.Not.EqualTo(credit2.ID));
        }

        [Test]
        public void Bank_EmptyLists_InitializedCorrectly()
        {
            // Act
            var bank = new Bank("Test Bank", "Test Address", "TB", 10000, 1000000, 30);

            // Assert
            Assert.That(bank.ListOfCredits.Count, Is.EqualTo(0));
            Assert.That(bank.ListOfAccounts.Count, Is.EqualTo(0));
        }

        [Test]
        public void Credit_InterestCalculation_ValidRange()
        {
            // Arrange
            double[] interestRates = { 0.01, 0.05, 0.10, 0.15, 0.20 };

            foreach (double rate in interestRates)
            {
                // Act
                var credit = new Credit("Test Credit", rate, _mockCurrency, _mockBank, 1);

                // Assert
                Assert.That(credit.Interest, Is.EqualTo(rate));
                Assert.That(credit.Interest, Is.GreaterThan(0.0));
                Assert.That(credit.Interest, Is.LessThan(1.0)); // Assuming interest is percentage in decimal form
            }
        }
    }
}
