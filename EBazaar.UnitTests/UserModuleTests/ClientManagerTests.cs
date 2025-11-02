using NUnit.Framework;
using NSubstitute;
using EShoppy.User_Module;
using EShoppy.User_Module.Interfaces;
using EShoppy.Finantial_Module.Interfaces;
using EShoppy.Finantial_Module;
using EShoppy.Transactional_Module.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EBazaar.UnitTests.UserModuleTests
{
    [TestFixture]
    public class ClientManagerTests
    {
        private ClientManager _clientManager;
        private IFinanceManager _mockFinanceManager;
        private IAccount _mockAccount;
        private ICurrency _mockCurrency;

        [SetUp]
        public void Setup()
        {
            _mockFinanceManager = Substitute.For<IFinanceManager>();
            _mockAccount = Substitute.For<IAccount>();
            _mockCurrency = Substitute.For<ICurrency>();
            _clientManager = new ClientManager(_mockFinanceManager);

            // Setup mock account
            _mockAccount.ID.Returns(Guid.NewGuid());
            _mockAccount.Balance.Returns(1000.0);
            _mockAccount.CreditPayment.Returns(0.0);
            _mockAccount.CreditAvailable.Returns(false);
        }

        [Test]
        public void RegisterUser_ValidInput_Success()
        {
            // Arrange
            string firstName = "John";
            string lastName = "Doe";
            string email = "john@email.com";
            string password = "password123";
            string place = "Belgrade";
            DateTime dateOfBirth = new DateTime(1990, 1, 1);
            var accounts = new List<IAccount> { _mockAccount };

            // Act
            _clientManager.RegisterUser(firstName, lastName, email, password, place, dateOfBirth, accounts);

            // Assert
            var clients = _clientManager.GetAllClients();
            Assert.That(clients.Count, Is.EqualTo(1));
            
            var user = clients.First() as IUser;
            Assert.That(user, Is.Not.Null);
            Assert.That(user.FirstName, Is.EqualTo(firstName));
            Assert.That(user.LastName, Is.EqualTo(lastName));
            Assert.That(user.Email, Is.EqualTo(email));
        }

        [Test]
        public void RegisterOrg_ValidInput_Success()
        {
            // Arrange
            string name = "Tech Company";
            string pib = "123456789";
            string place = "Belgrade";
            DateTime dateOfEst = new DateTime(2020, 1, 1);
            var accounts = new List<IAccount> { _mockAccount };

            // Act
            _clientManager.RegisterOrg(name, pib, place, dateOfEst, accounts);

            // Assert
            var clients = _clientManager.GetAllClients();
            Assert.That(clients.Count, Is.EqualTo(1));
            
            var organization = clients.First() as IOrganization;
            Assert.That(organization, Is.Not.Null);
            Assert.That(organization.Name, Is.EqualTo(name));
            Assert.That(organization.PIB, Is.EqualTo(pib));
        }

        [Test]
        public void GetClientByID_ValidID_ReturnsClient()
        {
            // Arrange
            _clientManager.RegisterUser("John", "Doe", "john@email.com", "pass", "Belgrade", DateTime.Now, null);
            var clients = _clientManager.GetAllClients();
            var clientId = clients.First().ID;

            // Act
            var retrievedClient = _clientManager.GetClientByID(clientId);

            // Assert
            Assert.That(retrievedClient, Is.Not.Null);
            Assert.That(retrievedClient.ID, Is.EqualTo(clientId));
        }

        [Test]
        public void GetClientByID_InvalidID_ReturnsNull()
        {
            // Arrange
            Guid invalidId = Guid.NewGuid();

            // Act
            var result = _clientManager.GetClientByID(invalidId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void ChangeUserAccount_ValidInput_UpdatesAccounts()
        {
            // Arrange
            var user = new User("John", "Doe", "john@email.com", "pass", DateTime.Now, "Belgrade");
            var newAccounts = new List<IAccount> { _mockAccount };

            // Act
            _clientManager.ChangeUserAccount(user, newAccounts);

            // Assert
            Assert.That(user.ListOfAccounts, Is.EqualTo(newAccounts));
        }

        [Test]
        public void ChangeOrgAccount_ValidInput_UpdatesAccounts()
        {
            // Arrange
            var organization = new Organization("Company", "123456", "Belgrade", DateTime.Now);
            var newAccounts = new List<IAccount> { _mockAccount };

            // Act
            _clientManager.ChangeOrgAccount(organization, newAccounts);

            // Assert
            Assert.That(organization.ListOfAccounts, Is.EqualTo(newAccounts));
        }

        [Test]
        public void AddFunds_UserWithoutCredit_AddsToBalance()
        {
            // Arrange
            var user = new User("John", "Doe", "john@email.com", "pass", DateTime.Now, "Belgrade");
            user.ListOfAccounts.Add(_mockAccount);
            
            _mockAccount.CreditAvailable.Returns(false);
            _mockAccount.CreditPayment.Returns(0.0);
            _mockFinanceManager.Convert(_mockCurrency, 100.0).Returns(100.0);

            // Act
            _clientManager.AddFunds(user, 100.0, _mockCurrency);

            // Assert
            _mockFinanceManager.Received(1).Convert(_mockCurrency, 100.0);
            _mockFinanceManager.Received(1).AccountPayment(_mockAccount.ID, 100.0);
            _mockFinanceManager.DidNotReceive().CreditPayment(Arg.Any<Guid>(), Arg.Any<double>());
        }

        [Test]
        public void AddFunds_UserWithCredit_PaysCreditFirst()
        {
            // Arrange
            var user = new User("John", "Doe", "john@email.com", "pass", DateTime.Now, "Belgrade");
            user.ListOfAccounts.Add(_mockAccount);
            
            _mockAccount.CreditAvailable.Returns(true);
            _mockAccount.CreditPayment.Returns(500.0);
            _mockFinanceManager.Convert(_mockCurrency, 200.0).Returns(200.0);

            // Act
            _clientManager.AddFunds(user, 200.0, _mockCurrency);

            // Assert
            _mockFinanceManager.Received(1).Convert(_mockCurrency, 200.0);
            _mockFinanceManager.Received(1).CreditPayment(_mockAccount.ID, 200.0);
            _mockFinanceManager.DidNotReceive().AccountPayment(Arg.Any<Guid>(), Arg.Any<double>());
        }

        [Test]
        public void AddFunds_OrganizationBelowMinimum_RejectsDeposit()
        {
            // Arrange
            var organization = new Organization("Company", "123456", "Belgrade", DateTime.Now);
            organization.ListOfAccounts.Add(_mockAccount);
            
            _mockFinanceManager.Convert(_mockCurrency, 5000.0).Returns(5000.0); // Below 10,000 RSD minimum

            // Act
            _clientManager.AddFunds(organization, 5000.0, _mockCurrency);

            // Assert
            _mockFinanceManager.Received(1).Convert(_mockCurrency, 5000.0);
            _mockFinanceManager.DidNotReceive().AccountPayment(Arg.Any<Guid>(), Arg.Any<double>());
            _mockFinanceManager.DidNotReceive().CreditPayment(Arg.Any<Guid>(), Arg.Any<double>());
        }

        [Test]
        public void AddFunds_OrganizationAboveMinimum_ProcessesDeposit()
        {
            // Arrange
            var organization = new Organization("Company", "123456", "Belgrade", DateTime.Now);
            organization.ListOfAccounts.Add(_mockAccount);
            
            _mockAccount.CreditAvailable.Returns(false);
            _mockFinanceManager.Convert(_mockCurrency, 15000.0).Returns(15000.0); // Above 10,000 RSD minimum

            // Act
            _clientManager.AddFunds(organization, 15000.0, _mockCurrency);

            // Assert
            _mockFinanceManager.Received(1).Convert(_mockCurrency, 15000.0);
            _mockFinanceManager.Received(1).AccountPayment(_mockAccount.ID, 15000.0);
        }

        [TestCase(5000.0, false)] // Below minimum
        [TestCase(9999.0, false)] // Just below minimum
        [TestCase(10000.0, true)] // Exactly minimum
        [TestCase(15000.0, true)] // Above minimum
        public void AddFunds_OrganizationParametrized_ValidatesMinimum(double amount, bool shouldProcess)
        {
            // Arrange
            var organization = new Organization("Company", "123456", "Belgrade", DateTime.Now);
            organization.ListOfAccounts.Add(_mockAccount);
            
            _mockAccount.CreditAvailable.Returns(false);
            _mockFinanceManager.Convert(_mockCurrency, amount).Returns(amount);

            // Act
            _clientManager.AddFunds(organization, amount, _mockCurrency);

            // Assert
            if (shouldProcess)
            {
                _mockFinanceManager.Received(1).AccountPayment(_mockAccount.ID, amount);
            }
            else
            {
                _mockFinanceManager.DidNotReceive().AccountPayment(Arg.Any<Guid>(), Arg.Any<double>());
            }
        }

        [Test]
        public void AddFunds_ClientWithoutAccounts_HandlesGracefully()
        {
            // Arrange
            var user = new User("John", "Doe", "john@email.com", "pass", DateTime.Now, "Belgrade");
            // No accounts added

            // Act
            _clientManager.AddFunds(user, 100.0, _mockCurrency);

            // Assert
            _mockFinanceManager.DidNotReceive().Convert(Arg.Any<ICurrency>(), Arg.Any<double>());
            _mockFinanceManager.DidNotReceive().AccountPayment(Arg.Any<Guid>(), Arg.Any<double>());
        }

        [Test]
        public void AddFunds_NullClient_HandlesGracefully()
        {
            // Act
            _clientManager.AddFunds(null, 100.0, _mockCurrency);

            // Assert
            _mockFinanceManager.DidNotReceive().Convert(Arg.Any<ICurrency>(), Arg.Any<double>());
            _mockFinanceManager.DidNotReceive().AccountPayment(Arg.Any<Guid>(), Arg.Any<double>());
        }

        [Test]
        public void SearchHistory_ClientWithTransactions_ReturnsFiltered()
        {
            // Arrange
            var user = new User("John", "Doe", "john@email.com", "pass", DateTime.Now, "Belgrade");
            var mockTransaction1 = Substitute.For<ITransaction>();
            var mockTransaction2 = Substitute.For<ITransaction>();
            
            mockTransaction1.Date.Returns(DateTime.Now.AddDays(-5));
            mockTransaction1.Rating.Returns(5);
            mockTransaction2.Date.Returns(DateTime.Now.AddDays(-10));
            mockTransaction2.Rating.Returns(3);
            
            user.ListOfBuyingTransaction.Add(mockTransaction1);
            user.ListOfSellingTransaction.Add(mockTransaction2);

            // Act
            var result = _clientManager.SearchHistory(user, DateTime.Now.AddDays(-7), null, null);

            // Assert
            Assert.That(result.Count, Is.EqualTo(1)); // Only transaction1 is within date range
            Assert.That(result[0], Is.EqualTo(mockTransaction1));
        }

        [Test]
        public void SearchHistory_FilterByTransactionType_ReturnsCorrectType()
        {
            // Arrange
            var user = new User("John", "Doe", "john@email.com", "pass", DateTime.Now, "Belgrade");
            var buyingTransaction = Substitute.For<ITransaction>();
            var sellingTransaction = Substitute.For<ITransaction>();
            
            user.ListOfBuyingTransaction.Add(buyingTransaction);
            user.ListOfSellingTransaction.Add(sellingTransaction);

            // Act - Filter for buying transactions (type 0)
            var buyingResult = _clientManager.SearchHistory(user, null, 0, null);
            
            // Act - Filter for selling transactions (type 1)  
            var sellingResult = _clientManager.SearchHistory(user, null, 1, null);

            // Assert
            Assert.That(buyingResult.Count, Is.EqualTo(1));
            Assert.That(buyingResult[0], Is.EqualTo(buyingTransaction));
            
            Assert.That(sellingResult.Count, Is.EqualTo(1));
            Assert.That(sellingResult[0], Is.EqualTo(sellingTransaction));
        }
    }
}
