using NUnit.Framework;
using NSubstitute;
using EShoppy.Transactional_Module;
using EShoppy.Transactional_Module.Interfaces;
using EShoppy.User_Module.Interfaces;
using EShoppy.Logistic_Module.Interfaces;
using System;

namespace EBazaar.UnitTests.TransactionModuleTests
{
    [TestFixture]
    public class TransactionAndTypeTests
    {
        private IClient _mockCustomer;
        private IOffer _mockOffer;
        private ITransactionType _mockTransactionType;

        [SetUp]
        public void Setup()
        {
            _mockCustomer = Substitute.For<IClient>();
            _mockOffer = Substitute.For<IOffer>();
            _mockTransactionType = Substitute.For<ITransactionType>();
            
            _mockCustomer.ID.Returns(Guid.NewGuid());
            _mockOffer.ID.Returns(Guid.NewGuid());
            _mockTransactionType.ID.Returns(Guid.NewGuid());
        }

        [Test]
        public void TransactionType_Creation_ValidProperties()
        {
            // Arrange
            string description = "Test Transaction Type";

            // Act
            var transactionType = new TransactionType(description);

            // Assert
            Assert.That(transactionType.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(transactionType.Description, Is.EqualTo(description));
        }

        [Test]
        public void FullPaymentType_Creation_ValidProperties()
        {
            // Act
            var fullPaymentType = new FullPaymentType();

            // Assert
            Assert.That(fullPaymentType.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(fullPaymentType.Description, Does.Contain("Full Payment"));
            Assert.That(fullPaymentType.Description, Does.Contain("Complete amount paid immediately"));
        }

        [Test]
        public void InstallmentPaymentType_Creation_ValidProperties()
        {
            // Act
            var installmentType = new InstallmentPaymentType();

            // Assert
            Assert.That(installmentType.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(installmentType.Description, Does.Contain("Installment Payment"));
            Assert.That(installmentType.Description, Does.Contain("3 monthly payments"));
            Assert.That(installmentType.Description, Does.Contain("no interest"));
        }

        [Test]
        public void TransactionType_UniqueIDs_Generated()
        {
            // Arrange & Act
            var type1 = new TransactionType("Type 1");
            var type2 = new TransactionType("Type 2");

            // Assert
            Assert.That(type1.ID, Is.Not.EqualTo(type2.ID));
        }

        [Test]
        public void Transaction_Creation_ValidProperties()
        {
            // Arrange
            double price = 1000.0;
            double discount = 0.1;
            int rating = 5;

            // Act
            var transaction = new Transaction(_mockCustomer, _mockOffer, _mockTransactionType, price, discount, rating);

            // Assert
            Assert.That(transaction.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(transaction.Customer, Is.EqualTo(_mockCustomer));
            Assert.That(transaction.Offer, Is.EqualTo(_mockOffer));
            Assert.That(transaction.TransactionType, Is.EqualTo(_mockTransactionType));
            Assert.That(transaction.Price, Is.EqualTo(price));
            Assert.That(transaction.Discount, Is.EqualTo(discount));
            Assert.That(transaction.Rating, Is.EqualTo(rating));
            Assert.That(transaction.Date, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromSeconds(1)));
        }

        [TestCase(500.0, 0.0, 1)]
        [TestCase(1500.0, 0.15, 3)]
        [TestCase(2000.0, 0.25, 5)]
        [TestCase(100.0, 0.05, 4)]
        public void Transaction_ParametrizedCreation_ValidProperties(double price, double discount, int rating)
        {
            // Act
            var transaction = new Transaction(_mockCustomer, _mockOffer, _mockTransactionType, price, discount, rating);

            // Assert
            Assert.That(transaction.Price, Is.EqualTo(price));
            Assert.That(transaction.Discount, Is.EqualTo(discount));
            Assert.That(transaction.Rating, Is.EqualTo(rating));
            Assert.That(transaction.Customer, Is.EqualTo(_mockCustomer));
            Assert.That(transaction.Offer, Is.EqualTo(_mockOffer));
        }

        [Test]
        public void Transaction_UniqueIDs_Generated()
        {
            // Arrange & Act
            var transaction1 = new Transaction(_mockCustomer, _mockOffer, _mockTransactionType, 100.0, 0.0, 5);
            var transaction2 = new Transaction(_mockCustomer, _mockOffer, _mockTransactionType, 200.0, 0.1, 4);

            // Assert
            Assert.That(transaction1.ID, Is.Not.EqualTo(transaction2.ID));
        }

        [Test]
        public void Transaction_DateSetToNow_WithinReasonableTime()
        {
            // Arrange
            var beforeCreation = DateTime.Now;

            // Act
            var transaction = new Transaction(_mockCustomer, _mockOffer, _mockTransactionType, 100.0, 0.0, 5);

            // Assert
            var afterCreation = DateTime.Now;
            Assert.That(transaction.Date, Is.GreaterThanOrEqualTo(beforeCreation));
            Assert.That(transaction.Date, Is.LessThanOrEqualTo(afterCreation));
        }

        [Test]
        public void ShoppingTransaction_Creation_EmptyList()
        {
            // Act
            var shoppingTransaction = new ShoppingTransaction();

            // Assert
            Assert.That(shoppingTransaction.ListOfTransactions, Is.Not.Null);
            Assert.That(shoppingTransaction.ListOfTransactions.Count, Is.EqualTo(0));
        }

        [TestCase(1, 2, 3, 4, 5)]
        [TestCase(5, 4, 3, 2, 1)]
        [TestCase(3, 5, 1, 4, 2)]
        public void Transaction_RatingRange_ValidValues(params int[] ratings)
        {
            foreach (int rating in ratings)
            {
                // Act
                var transaction = new Transaction(_mockCustomer, _mockOffer, _mockTransactionType, 100.0, 0.0, rating);

                // Assert
                Assert.That(transaction.Rating, Is.EqualTo(rating));
                Assert.That(transaction.Rating, Is.GreaterThanOrEqualTo(1));
                Assert.That(transaction.Rating, Is.LessThanOrEqualTo(5));
            }
        }
    }
}
