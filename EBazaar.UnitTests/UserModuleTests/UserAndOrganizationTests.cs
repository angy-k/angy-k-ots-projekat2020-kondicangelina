using NUnit.Framework;
using NSubstitute;
using EShoppy.User_Module;
using EShoppy.User_Module.Interfaces;
using EShoppy.Finantial_Module.Interfaces;
using System;
using System.Collections.Generic;

namespace EBazaar.UnitTests.UserModuleTests
{
    [TestFixture]
    public class UserAndOrganizationTests
    {
        private IAccount _mockAccount;

        [SetUp]
        public void Setup()
        {
            _mockAccount = Substitute.For<IAccount>();
            _mockAccount.ID.Returns(Guid.NewGuid());
        }

        [Test]
        public void User_Creation_ValidProperties()
        {
            // Arrange
            string firstName = "John";
            string lastName = "Doe";
            string email = "john.doe@email.com";
            string password = "password123";
            DateTime dateOfBirth = new DateTime(1990, 1, 1);
            string place = "Belgrade";

            // Act
            var user = new User(firstName, lastName, email, password, dateOfBirth, place);

            // Assert
            Assert.That(user.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(user.FirstName, Is.EqualTo(firstName));
            Assert.That(user.LastName, Is.EqualTo(lastName));
            Assert.That(user.Email, Is.EqualTo(email));
            Assert.That(user.Password, Is.EqualTo(password));
            Assert.That(user.DateOfBirth, Is.EqualTo(dateOfBirth));
            Assert.That(user.Place, Is.EqualTo(place));
            Assert.That(user.ListOfBuyingTransaction, Is.Not.Null);
            Assert.That(user.ListOfSellingTransaction, Is.Not.Null);
            Assert.That(user.ListOfAccounts, Is.Not.Null);
        }

        [TestCase("Ana", "Petrovic", "ana@email.com", "pass123", "Novi Sad")]
        [TestCase("Marko", "Jovanovic", "marko@email.com", "secure456", "Nis")]
        [TestCase("Milica", "Stojanovic", "milica@email.com", "mypass789", "Kragujevac")]
        public void User_ParametrizedCreation_ValidProperties(string firstName, string lastName, string email, string password, string place)
        {
            // Arrange
            DateTime dateOfBirth = new DateTime(1985, 5, 15);

            // Act
            var user = new User(firstName, lastName, email, password, dateOfBirth, place);

            // Assert
            Assert.That(user.FirstName, Is.EqualTo(firstName));
            Assert.That(user.LastName, Is.EqualTo(lastName));
            Assert.That(user.Email, Is.EqualTo(email));
            Assert.That(user.Password, Is.EqualTo(password));
            Assert.That(user.Place, Is.EqualTo(place));
            Assert.That(user.DateOfBirth, Is.EqualTo(dateOfBirth));
        }

        [Test]
        public void User_WithAccounts_InitializesCorrectly()
        {
            // Arrange
            var accounts = new List<IAccount> { _mockAccount };

            // Act
            var user = new User("John", "Doe", "john@email.com", "pass", DateTime.Now, "Belgrade", accounts);

            // Assert
            Assert.That(user.ListOfAccounts.Count, Is.EqualTo(1));
            Assert.That(user.ListOfAccounts[0], Is.EqualTo(_mockAccount));
        }

        [Test]
        public void Organization_Creation_ValidProperties()
        {
            // Arrange
            string name = "Tech Company";
            string pib = "123456789";
            string place = "Belgrade";
            DateTime dateOfEst = new DateTime(2020, 1, 1);

            // Act
            var organization = new Organization(name, pib, place, dateOfEst);

            // Assert
            Assert.That(organization.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(organization.Name, Is.EqualTo(name));
            Assert.That(organization.PIB, Is.EqualTo(pib));
            Assert.That(organization.Place, Is.EqualTo(place));
            Assert.That(organization.DateOfEst, Is.EqualTo(dateOfEst));
            Assert.That(organization.ListOfBuyingTransaction, Is.Not.Null);
            Assert.That(organization.ListOfSellingTransaction, Is.Not.Null);
            Assert.That(organization.ListOfAccounts, Is.Not.Null);
        }

        [TestCase("IT Solutions", "111222333", "Novi Sad")]
        [TestCase("Marketing Agency", "444555666", "Nis")]
        [TestCase("Construction Co", "777888999", "Subotica")]
        public void Organization_ParametrizedCreation_ValidProperties(string name, string pib, string place)
        {
            // Arrange
            DateTime dateOfEst = new DateTime(2015, 3, 10);

            // Act
            var organization = new Organization(name, pib, place, dateOfEst);

            // Assert
            Assert.That(organization.Name, Is.EqualTo(name));
            Assert.That(organization.PIB, Is.EqualTo(pib));
            Assert.That(organization.Place, Is.EqualTo(place));
            Assert.That(organization.DateOfEst, Is.EqualTo(dateOfEst));
        }

        [Test]
        public void Organization_WithAccounts_InitializesCorrectly()
        {
            // Arrange
            var accounts = new List<IAccount> { _mockAccount };

            // Act
            var organization = new Organization("Company", "123456", "Belgrade", DateTime.Now, accounts);

            // Assert
            Assert.That(organization.ListOfAccounts.Count, Is.EqualTo(1));
            Assert.That(organization.ListOfAccounts[0], Is.EqualTo(_mockAccount));
        }

        [Test]
        public void User_UniqueIDs_Generated()
        {
            // Arrange & Act
            var user1 = new User("John", "Doe", "john@email.com", "pass", DateTime.Now, "Belgrade");
            var user2 = new User("Jane", "Smith", "jane@email.com", "pass", DateTime.Now, "Novi Sad");

            // Assert
            Assert.That(user1.ID, Is.Not.EqualTo(user2.ID));
        }

        [Test]
        public void Organization_UniqueIDs_Generated()
        {
            // Arrange & Act
            var org1 = new Organization("Company A", "123456", "Belgrade", DateTime.Now);
            var org2 = new Organization("Company B", "654321", "Novi Sad", DateTime.Now);

            // Assert
            Assert.That(org1.ID, Is.Not.EqualTo(org2.ID));
        }

        [Test]
        public void User_EmptyLists_InitializedCorrectly()
        {
            // Act
            var user = new User("John", "Doe", "john@email.com", "pass", DateTime.Now, "Belgrade");

            // Assert
            Assert.That(user.ListOfBuyingTransaction.Count, Is.EqualTo(0));
            Assert.That(user.ListOfSellingTransaction.Count, Is.EqualTo(0));
            Assert.That(user.ListOfAccounts.Count, Is.EqualTo(0));
        }

        [Test]
        public void Organization_EmptyLists_InitializedCorrectly()
        {
            // Act
            var organization = new Organization("Company", "123456", "Belgrade", DateTime.Now);

            // Assert
            Assert.That(organization.ListOfBuyingTransaction.Count, Is.EqualTo(0));
            Assert.That(organization.ListOfSellingTransaction.Count, Is.EqualTo(0));
            Assert.That(organization.ListOfAccounts.Count, Is.EqualTo(0));
        }
    }
}
