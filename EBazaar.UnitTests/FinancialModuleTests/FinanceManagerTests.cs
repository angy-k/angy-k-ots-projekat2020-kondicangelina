using NUnit.Framework;
using NSubstitute;
using EShoppy.Finantial_Module;
using EShoppy.Finantial_Module.Interfaces;
using System;
using System.Collections.Generic;

namespace EBazaar.UnitTests.FinancialModuleTests
{
    [TestFixture]
    public class FinanceManagerTests
    {
        private FinanceManager _financeManager;
        private IBank _mockBank;
        private ICurrency _mockCurrency;

        [SetUp]
        public void Setup()
        {
            _financeManager = new FinanceManager();
            _mockBank = Substitute.For<IBank>();
            _mockCurrency = Substitute.For<ICurrency>();
            
            // Setup mock bank
            _mockBank.ID.Returns(Guid.NewGuid());
            _mockBank.Name.Returns("Test Bank");
            _mockBank.ListOfAccounts.Returns(new List<IAccount>());
            _mockBank.ListOfCredits.Returns(new List<ICredit>());
        }

        [Test]
        public void CreateAccount_ValidInput_Success()
        {
            // Arrange
            string accountNumber = "123456789";
            double balance = 1000.0;
            double creditPayment = 0.0;
            bool creditAvailable = true;

            // Act
            var account = _financeManager.CreateAccount(accountNumber, _mockBank, balance, creditPayment, creditAvailable);

            // Assert
            Assert.That(account, Is.Not.Null);
            Assert.That(account.AccountNumber, Is.EqualTo(accountNumber));
            Assert.That(account.Balance, Is.EqualTo(balance));
            Assert.That(account.CreditPayment, Is.EqualTo(creditPayment));
            Assert.That(account.CreditAvailable, Is.EqualTo(creditAvailable));
        }

        [Test]
        public void CreateBank_ValidInput_Success()
        {
            // Arrange
            string name = "New Bank";
            string address = "123 Main St";
            string accountPrefix = "NB";
            double minCredit = 10000.0;
            double maxCredit = 1000000.0;
            int maxYear = 30;

            // Act
            _financeManager.CreateBank(name, address, null, accountPrefix, null, minCredit, maxCredit, maxYear);

            // Assert - This test verifies the method completes without exception
            Assert.Pass("Bank created successfully");
        }

        [Test]
        public void CreateCredit_ValidInput_Success()
        {
            // Arrange
            string creditName = "Personal Loan";
            double interest = 0.05;
            int minYear = 1;

            // Act
            _financeManager.CreateCredit(creditName, interest, _mockCurrency, _mockBank, minYear);

            // Assert
            Assert.That(_mockBank.ListOfCredits.Count, Is.EqualTo(1));
            var credit = _mockBank.ListOfCredits[0];
            Assert.That(credit.Name, Is.EqualTo(creditName));
            Assert.That(credit.Interest, Is.EqualTo(interest));
            Assert.That(credit.MinimumYear, Is.EqualTo(minYear));
        }

        [Test]
        public void AccountPayment_ValidAccount_IncreasesBalance()
        {
            // Arrange
            var account = _financeManager.CreateAccount("123456", _mockBank, 1000.0, 0.0, false);
            double paymentAmount = 500.0;
            double expectedBalance = 1500.0;

            // Act
            _financeManager.AccountPayment(account.ID, paymentAmount);

            // Assert
            Assert.That(account.Balance, Is.EqualTo(expectedBalance));
        }

        [Test]
        public void CreditPayment_ValidAccount_DecreasesDebt()
        {
            // Arrange
            var account = _financeManager.CreateAccount("123456", _mockBank, 1000.0, 2000.0, false);
            double paymentAmount = 500.0;
            double expectedDebt = 1500.0;

            // Act
            _financeManager.CreditPayment(account.ID, paymentAmount);

            // Assert
            Assert.That(account.CreditPayment, Is.EqualTo(expectedDebt));
        }

        [Test]
        public void CreditPayment_PaymentExceedsDebt_SetsDebtToZero()
        {
            // Arrange
            var account = _financeManager.CreateAccount("123456", _mockBank, 1000.0, 500.0, false);
            double paymentAmount = 1000.0;

            // Act
            _financeManager.CreditPayment(account.ID, paymentAmount);

            // Assert
            Assert.That(account.CreditPayment, Is.EqualTo(0.0));
        }

        [Test]
        public void Convert_SerbianDinar_ReturnsOriginalAmount()
        {
            // Arrange
            var rsd = new SerbianDinar();
            double amount = 1000.0;

            // Act
            double result = _financeManager.Convert(rsd, amount);

            // Assert
            Assert.That(result, Is.EqualTo(amount));
        }

        [Test]
        public void Convert_Euro_ReturnsConvertedAmount()
        {
            // Arrange
            var euro = new Euro();
            double amount = 100.0;
            double expectedResult = 11700.0; // 100 * 117

            // Act
            double result = _financeManager.Convert(euro, amount);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult));
        }

        [TestCase(100.0, 117.0, 11700.0)] // Euro
        [TestCase(100.0, 110.0, 11000.0)] // USD
        [TestCase(100.0, 72.0, 7200.0)]   // AUD
        [TestCase(100.0, 360.0, 36000.0)] // KWD
        public void Convert_ParametrizedCurrencies_ReturnsCorrectAmount(double amount, double currencyValue, double expectedResult)
        {
            // Arrange
            _mockCurrency.Value.Returns(currencyValue);
            _mockCurrency.Code.Returns("TEST");

            // Act
            double result = _financeManager.Convert(_mockCurrency, amount);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult));
        }

        [Test]
        public void CheckBalance_ValidAccount_ReturnsBalance()
        {
            // Arrange
            var account = _financeManager.CreateAccount("123456", _mockBank, 1500.0, 0.0, false);

            // Act
            double balance = _financeManager.CheckBalance(account.ID);

            // Assert
            Assert.That(balance, Is.EqualTo(1500.0));
        }

        [Test]
        public void CheckBalance_InvalidAccount_ReturnsZero()
        {
            // Arrange
            Guid invalidAccountId = Guid.NewGuid();

            // Act
            double balance = _financeManager.CheckBalance(invalidAccountId);

            // Assert
            Assert.That(balance, Is.EqualTo(0.0));
        }

        [Test]
        public void GetAccountByID_ValidID_ReturnsAccount()
        {
            // Arrange
            var account = _financeManager.CreateAccount("123456", _mockBank, 1000.0, 0.0, false);

            // Act
            var retrievedAccount = _financeManager.GetAccountByID(account.ID);

            // Assert
            Assert.That(retrievedAccount, Is.Not.Null);
            Assert.That(retrievedAccount.AccountNumber, Is.EqualTo("123456"));
        }

        [Test]
        public void GetAccountByID_InvalidID_ReturnsNull()
        {
            // Arrange
            Guid invalidId = Guid.NewGuid();

            // Act
            var retrievedAccount = _financeManager.GetAccountByID(invalidId);

            // Assert
            Assert.That(retrievedAccount, Is.Null);
        }
    }
}
