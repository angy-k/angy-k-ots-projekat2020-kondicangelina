using EShoppy.Transactional_Module.Interfaces;
using EShoppy.User_Module.Interfaces;
using EShoppy.Logistic_Module.Interfaces;
using EShoppy.Finantial_Module.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EShoppy.Transactional_Module
{
    public class TransactionManager : ITransactionManager
    {
        private ShoppingTransaction _shoppingTransaction;
        private IFinanceManager _financeManager;
        private List<ITransactionType> _transactionTypes;
        private Dictionary<Guid, IClient> _clients;
        private Dictionary<Guid, IOffer> _offers;

        public TransactionManager(IFinanceManager financeManager)
        {
            _shoppingTransaction = new ShoppingTransaction();
            _financeManager = financeManager ?? throw new ArgumentNullException(nameof(financeManager));
            _transactionTypes = new List<ITransactionType>
            {
                new FullPaymentType(),
                new InstallmentPaymentType()
            };
            _clients = new Dictionary<Guid, IClient>();
            _offers = new Dictionary<Guid, IOffer>();
        }

        public void CreateTransaction(Guid customerID, Guid offerID, Guid transactionTypeID, int rating)
        {
            try
            {
                // Step a: Get customer information by ID
                var customer = GetCustomerByID(customerID);
                if (customer == null)
                {
                    LogError("Customer not found");
                    SendEmail(customerID, "Transaction failed - customer not found");
                    return;
                }

                // Step b: Define current transaction date
                var transactionDate = DateTime.Now;

                // Get offer and transaction type
                var offer = GetOfferByID(offerID);
                if (offer == null)
                {
                    LogError("Offer not found");
                    SendEmail(customerID, "Transaction failed - offer not found");
                    return;
                }

                var transactionType = GetTransactionTypeByID(transactionTypeID);
                if (transactionType == null)
                {
                    LogError("Transaction type not found");
                    SendEmail(customerID, "Transaction failed - invalid transaction type");
                    return;
                }

                // Step c: Calculate transaction price from offer
                double transactionPrice = offer.Price;

                // Step d: Include rating in transaction
                // (Rating is already provided as parameter)

                // Step e: Calculate potential discount
                double totalDiscount = CalculateDiscount(offer, transactionDate);

                // Apply discount to price
                double finalPrice = transactionPrice * (1 - totalDiscount);

                // Step f: Check account balance
                var customerAccount = customer.ListOfAccounts?.FirstOrDefault();
                if (customerAccount == null)
                {
                    LogError("Customer has no accounts");
                    SendEmail(customerID, "Transaction failed - no account found");
                    return;
                }

                double accountBalance = _financeManager.CheckBalance(customerAccount.ID);

                // Step g: Process transaction based on type and balance
                bool isFullPayment = transactionType is FullPaymentType;
                double requiredAmount = isFullPayment ? finalPrice : finalPrice / 3; // First installment

                if (accountBalance >= requiredAmount)
                {
                    // Create transaction
                    var transaction = new Transaction(customer, offer, transactionType, finalPrice, totalDiscount, rating);

                    if (isFullPayment)
                    {
                        ProcessFullPayment(transaction, customer, offer);
                    }
                    else
                    {
                        ProcessInstallmentPayment(transaction, customer, offer);
                    }

                    // Save transaction
                    _shoppingTransaction.ListOfTransactions.Add(transaction);
                    
                    // Add to customer's transaction lists
                    customer.ListOfBuyingTransaction.Add(transaction);
                    offer.Client.ListOfSellingTransaction.Add(transaction);

                    SendEmail(customerID, $"Transaction completed successfully. Amount: {finalPrice:F2} RSD");
                }
                else
                {
                    // Step h: Insufficient funds
                    SendEmail(customerID, $"Transaction failed - insufficient funds. Required: {requiredAmount:F2} RSD, Available: {accountBalance:F2} RSD");
                }
            }
            catch (Exception ex)
            {
                LogError($"Error in CreateTransaction: {ex.Message}");
                SendEmail(customerID, "Transaction failed due to system error");
            }
        }

        private double CalculateDiscount(IOffer offer, DateTime transactionDate)
        {
            double totalDiscount = 0.0;

            // Discount 1: 12% if offer is older than 6 months
            var sixMonthsAgo = transactionDate.AddMonths(-6);
            if (offer.SubmitionDate < sixMonthsAgo)
            {
                totalDiscount += 0.12;
            }

            // Discount 2: 5% if transaction is in December or January (holiday season)
            if (transactionDate.Month == 12 || transactionDate.Month == 1)
            {
                totalDiscount += 0.05;
            }

            // Discount 3: 5% if offer has more than 3 products
            if (offer.ListOfProducts.Count > 3)
            {
                totalDiscount += 0.05;
            }

            return Math.Min(totalDiscount, 1.0); // Cap at 100% discount
        }

        private void ProcessFullPayment(ITransaction transaction, IClient customer, IOffer offer)
        {
            var customerAccount = customer.ListOfAccounts.First();
            var sellerAccount = offer.Client.ListOfAccounts?.FirstOrDefault();

            // Deduct full amount from customer
            double finalAmount = transaction.Price - (transaction.Price * transaction.Discount);
            _financeManager.AccountPayment(customerAccount.ID, -finalAmount);

            // Add full amount to seller (if seller has account)
            if (sellerAccount != null)
            {
                _financeManager.AccountPayment(sellerAccount.ID, finalAmount);
            }

            SendEmail(customer.ID, $"Full payment processed: {finalAmount:F2} RSD");
        }

        private void ProcessInstallmentPayment(ITransaction transaction, IClient customer, IOffer offer)
        {
            var customerAccount = customer.ListOfAccounts.First();
            var sellerAccount = offer.Client.ListOfAccounts?.FirstOrDefault();

            // Calculate first installment (1/3 of total)
            double finalAmount = transaction.Price - (transaction.Price * transaction.Discount);
            double firstInstallment = finalAmount / 3;

            // Deduct first installment from customer
            _financeManager.AccountPayment(customerAccount.ID, -firstInstallment);

            // Add first installment to seller (if seller has account)
            if (sellerAccount != null)
            {
                _financeManager.AccountPayment(sellerAccount.ID, firstInstallment);
            }

            SendEmail(customer.ID, $"First installment processed: {firstInstallment:F2} RSD. Remaining: {(finalAmount - firstInstallment):F2} RSD in 2 installments");
        }

        // Helper methods for accessing data (in real implementation, these would be injected)
        public void RegisterClient(IClient client)
        {
            _clients[client.ID] = client;
        }

        public void RegisterOffer(IOffer offer)
        {
            _offers[offer.ID] = offer;
        }

        public List<ITransaction> GetAllTransactions()
        {
            return _shoppingTransaction.ListOfTransactions.ToList();
        }

        public List<ITransactionType> GetTransactionTypes()
        {
            return _transactionTypes.ToList();
        }

        private IClient GetCustomerByID(Guid customerID)
        {
            _clients.TryGetValue(customerID, out var client);
            return client;
        }

        private IOffer GetOfferByID(Guid offerID)
        {
            _offers.TryGetValue(offerID, out var offer);
            return offer;
        }

        private ITransactionType GetTransactionTypeByID(Guid transactionTypeID)
        {
            return _transactionTypes.FirstOrDefault(t => t.ID == transactionTypeID);
        }

        private void LogError(string message)
        {
            Console.WriteLine($"ERROR: {message}");
        }

        private void SendEmail(Guid clientID, string message)
        {
            Console.WriteLine($"EMAIL to {clientID}: {message}");
        }
    }
}
