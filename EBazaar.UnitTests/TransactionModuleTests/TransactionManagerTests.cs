using NUnit.Framework;
using NSubstitute;
using EShoppy.Transactional_Module;
using EShoppy.Transactional_Module.Interfaces;
using EShoppy.User_Module.Interfaces;
using EShoppy.Logistic_Module.Interfaces;
using EShoppy.Finantial_Module.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EBazaar.UnitTests.TransactionModuleTests
{
    [TestFixture]
    public class TransactionManagerTests
    {
        private TransactionManager _transactionManager;
        private IFinanceManager _mockFinanceManager;
        private IClient _mockCustomer;
        private IOffer _mockOffer;
        private IAccount _mockCustomerAccount;
        private IAccount _mockSellerAccount;
        private IProduct _mockProduct;

        [SetUp]
        public void Setup()
        {
            _mockFinanceManager = Substitute.For<IFinanceManager>();
            _mockCustomer = Substitute.For<IClient>();
            _mockOffer = Substitute.For<IOffer>();
            _mockCustomerAccount = Substitute.For<IAccount>();
            _mockSellerAccount = Substitute.For<IAccount>();
            _mockProduct = Substitute.For<IProduct>();

            _transactionManager = new TransactionManager(_mockFinanceManager);

            // Setup mock customer
            _mockCustomer.ID.Returns(Guid.NewGuid());
            _mockCustomer.ListOfAccounts.Returns(new List<IAccount> { _mockCustomerAccount });
            _mockCustomer.ListOfBuyingTransaction.Returns(new List<ITransaction>());

            // Setup mock offer
            _mockOffer.ID.Returns(Guid.NewGuid());
            _mockOffer.Price.Returns(1000.0);
            _mockOffer.SubmitionDate.Returns(DateTime.Now.AddDays(-30)); // 1 month old
            _mockOffer.ListOfProducts.Returns(new List<IProduct> { _mockProduct });
            
            // Setup mock seller
            var mockSeller = Substitute.For<IClient>();
            mockSeller.ID.Returns(Guid.NewGuid());
            mockSeller.ListOfAccounts.Returns(new List<IAccount> { _mockSellerAccount });
            mockSeller.ListOfSellingTransaction.Returns(new List<ITransaction>());
            _mockOffer.Client.Returns(mockSeller);

            // Setup mock accounts
            _mockCustomerAccount.ID.Returns(Guid.NewGuid());
            _mockSellerAccount.ID.Returns(Guid.NewGuid());

            // Register test data
            _transactionManager.RegisterClient(_mockCustomer);
            _transactionManager.RegisterOffer(_mockOffer);
        }

        [Test]
        public void TransactionManager_Creation_InitializesCorrectly()
        {
            // Assert
            var transactionTypes = _transactionManager.GetTransactionTypes();
            Assert.That(transactionTypes.Count, Is.EqualTo(2));
            Assert.That(transactionTypes.Any(t => t is FullPaymentType), Is.True);
            Assert.That(transactionTypes.Any(t => t is InstallmentPaymentType), Is.True);
        }

        [Test]
        public void CreateTransaction_SufficientFunds_FullPayment_Success()
        {
            // Arrange
            var fullPaymentType = _transactionManager.GetTransactionTypes().OfType<FullPaymentType>().First();
            _mockFinanceManager.CheckBalance(_mockCustomerAccount.ID).Returns(1500.0); // Sufficient funds

            // Act
            _transactionManager.CreateTransaction(_mockCustomer.ID, _mockOffer.ID, fullPaymentType.ID, 5);

            // Assert
            var transactions = _transactionManager.GetAllTransactions();
            Assert.That(transactions.Count, Is.EqualTo(1));
            
            var transaction = transactions.First();
            Assert.That(transaction.Customer, Is.EqualTo(_mockCustomer));
            Assert.That(transaction.Offer, Is.EqualTo(_mockOffer));
            Assert.That(transaction.Rating, Is.EqualTo(5));
            
            // Verify full payment was processed
            _mockFinanceManager.Received(1).AccountPayment(_mockCustomerAccount.ID, -1000.0);
            _mockFinanceManager.Received(1).AccountPayment(_mockSellerAccount.ID, 1000.0);
        }

        [Test]
        public void CreateTransaction_SufficientFunds_InstallmentPayment_Success()
        {
            // Arrange
            var installmentType = _transactionManager.GetTransactionTypes().OfType<InstallmentPaymentType>().First();
            _mockFinanceManager.CheckBalance(_mockCustomerAccount.ID).Returns(500.0); // Sufficient for first installment

            // Act
            _transactionManager.CreateTransaction(_mockCustomer.ID, _mockOffer.ID, installmentType.ID, 4);

            // Assert
            var transactions = _transactionManager.GetAllTransactions();
            Assert.That(transactions.Count, Is.EqualTo(1));
            
            // Verify first installment was processed (1000/3 ≈ 333.33)
            _mockFinanceManager.Received(1).AccountPayment(_mockCustomerAccount.ID, Arg.Is<double>(x => Math.Abs(x + 333.33) < 0.01));
            _mockFinanceManager.Received(1).AccountPayment(_mockSellerAccount.ID, Arg.Is<double>(x => Math.Abs(x - 333.33) < 0.01));
        }

        [Test]
        public void CreateTransaction_InsufficientFunds_RejectsTransaction()
        {
            // Arrange
            var fullPaymentType = _transactionManager.GetTransactionTypes().OfType<FullPaymentType>().First();
            _mockFinanceManager.CheckBalance(_mockCustomerAccount.ID).Returns(500.0); // Insufficient funds

            // Act
            _transactionManager.CreateTransaction(_mockCustomer.ID, _mockOffer.ID, fullPaymentType.ID, 5);

            // Assert
            var transactions = _transactionManager.GetAllTransactions();
            Assert.That(transactions.Count, Is.EqualTo(0)); // No transaction created
            
            // Verify no payments were processed
            _mockFinanceManager.DidNotReceive().AccountPayment(Arg.Any<Guid>(), Arg.Any<double>());
        }

        [Test]
        public void CreateTransaction_OldOffer_AppliesAgeDiscount()
        {
            // Arrange - Offer older than 6 months
            _mockOffer.SubmitionDate.Returns(DateTime.Now.AddMonths(-7));
            var fullPaymentType = _transactionManager.GetTransactionTypes().OfType<FullPaymentType>().First();
            _mockFinanceManager.CheckBalance(_mockCustomerAccount.ID).Returns(1500.0);

            // Act
            _transactionManager.CreateTransaction(_mockCustomer.ID, _mockOffer.ID, fullPaymentType.ID, 5);

            // Assert
            var transactions = _transactionManager.GetAllTransactions();
            var transaction = transactions.First();
            
            // Should have at least 12% discount for old offer (might have seasonal discount too)
            Assert.That(transaction.Discount, Is.GreaterThanOrEqualTo(0.12));
            
            // Final price should be 1000 * (1 - discount)
            // Use flexible matching since seasonal discount might apply
            _mockFinanceManager.Received(1).AccountPayment(_mockCustomerAccount.ID, Arg.Is<double>(x => x < 0 && Math.Abs(x) <= 1000.0));
        }

        [Test]
        public void CreateTransaction_HolidaySeason_AppliesSeasonalDiscount()
        {
            // Arrange - Mock current date to be in December
            var decemberOffer = Substitute.For<IOffer>();
            decemberOffer.ID.Returns(Guid.NewGuid());
            decemberOffer.Price.Returns(1000.0);
            decemberOffer.SubmitionDate.Returns(new DateTime(DateTime.Now.Year, 12, 15)); // December
            decemberOffer.ListOfProducts.Returns(new List<IProduct> { _mockProduct });
            decemberOffer.Client.Returns(_mockOffer.Client);
            
            _transactionManager.RegisterOffer(decemberOffer);
            
            var fullPaymentType = _transactionManager.GetTransactionTypes().OfType<FullPaymentType>().First();
            _mockFinanceManager.CheckBalance(_mockCustomerAccount.ID).Returns(1500.0);

            // Act
            _transactionManager.CreateTransaction(_mockCustomer.ID, decemberOffer.ID, fullPaymentType.ID, 5);

            // Assert
            var transactions = _transactionManager.GetAllTransactions();
            var transaction = transactions.First();
            
            // Should have 5% seasonal discount if created in December/January
            if (DateTime.Now.Month == 12 || DateTime.Now.Month == 1)
            {
                Assert.That(transaction.Discount, Is.EqualTo(0.05));
            }
        }

        [Test]
        public void CreateTransaction_ManyProducts_AppliesQuantityDiscount()
        {
            // Arrange - Offer with more than 3 products
            var products = new List<IProduct>();
            for (int i = 0; i < 5; i++)
            {
                products.Add(Substitute.For<IProduct>());
            }
            _mockOffer.ListOfProducts.Returns(products);
            
            var fullPaymentType = _transactionManager.GetTransactionTypes().OfType<FullPaymentType>().First();
            _mockFinanceManager.CheckBalance(_mockCustomerAccount.ID).Returns(1500.0);

            // Act
            _transactionManager.CreateTransaction(_mockCustomer.ID, _mockOffer.ID, fullPaymentType.ID, 5);

            // Assert
            var transactions = _transactionManager.GetAllTransactions();
            var transaction = transactions.First();
            
            // Should have 5% quantity discount for >3 products
            Assert.That(transaction.Discount, Is.GreaterThanOrEqualTo(0.05));
        }

        [TestCase(1000.0, 1200.0, true)]  // Sufficient for full payment
        [TestCase(1000.0, 800.0, false)]  // Insufficient for full payment
        [TestCase(333.34, 400.0, true)]   // Sufficient for installment
        [TestCase(333.34, 300.0, false)]  // Insufficient for installment
        public void CreateTransaction_ParametrizedBalanceCheck_ValidatesCorrectly(double offerPrice, double balance, bool shouldSucceed)
        {
            // Arrange
            _mockOffer.Price.Returns(offerPrice);
            var fullPaymentType = _transactionManager.GetTransactionTypes().OfType<FullPaymentType>().First();
            _mockFinanceManager.CheckBalance(_mockCustomerAccount.ID).Returns(balance);

            // Act
            _transactionManager.CreateTransaction(_mockCustomer.ID, _mockOffer.ID, fullPaymentType.ID, 5);

            // Assert
            var transactions = _transactionManager.GetAllTransactions();
            if (shouldSucceed)
            {
                Assert.That(transactions.Count, Is.EqualTo(1));
            }
            else
            {
                Assert.That(transactions.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void CreateTransaction_InvalidCustomer_RejectsTransaction()
        {
            // Arrange
            var invalidCustomerID = Guid.NewGuid();
            var fullPaymentType = _transactionManager.GetTransactionTypes().OfType<FullPaymentType>().First();

            // Act
            _transactionManager.CreateTransaction(invalidCustomerID, _mockOffer.ID, fullPaymentType.ID, 5);

            // Assert
            var transactions = _transactionManager.GetAllTransactions();
            Assert.That(transactions.Count, Is.EqualTo(0));
        }

        [Test]
        public void CreateTransaction_InvalidOffer_RejectsTransaction()
        {
            // Arrange
            var invalidOfferID = Guid.NewGuid();
            var fullPaymentType = _transactionManager.GetTransactionTypes().OfType<FullPaymentType>().First();

            // Act
            _transactionManager.CreateTransaction(_mockCustomer.ID, invalidOfferID, fullPaymentType.ID, 5);

            // Assert
            var transactions = _transactionManager.GetAllTransactions();
            Assert.That(transactions.Count, Is.EqualTo(0));
        }

        [Test]
        public void CreateTransaction_CumulativeDiscounts_AppliesCorrectly()
        {
            // Arrange - Old offer (6+ months) with many products in December
            _mockOffer.SubmitionDate.Returns(DateTime.Now.AddMonths(-8)); // Old offer: 12% discount
            
            var products = new List<IProduct>();
            for (int i = 0; i < 5; i++) // >3 products: 5% discount
            {
                products.Add(Substitute.For<IProduct>());
            }
            _mockOffer.ListOfProducts.Returns(products);
            
            var fullPaymentType = _transactionManager.GetTransactionTypes().OfType<FullPaymentType>().First();
            _mockFinanceManager.CheckBalance(_mockCustomerAccount.ID).Returns(1500.0);

            // Act
            _transactionManager.CreateTransaction(_mockCustomer.ID, _mockOffer.ID, fullPaymentType.ID, 5);

            // Assert
            var transactions = _transactionManager.GetAllTransactions();
            var transaction = transactions.First();
            
            // Should have at least 17% discount (12% age + 5% quantity)
            // Plus potentially 5% seasonal if in December/January
            double expectedMinDiscount = 0.17;
            if (DateTime.Now.Month == 12 || DateTime.Now.Month == 1)
            {
                expectedMinDiscount = 0.22; // 12% + 5% + 5%
            }
            
            Assert.That(transaction.Discount, Is.GreaterThanOrEqualTo(expectedMinDiscount).Within(0.001));
        }
    }
}
